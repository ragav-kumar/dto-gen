using DtoGen.Generator.Diagnostics;
using DtoGen.Generator.Models;
using DtoGen.Generator.Variants;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DtoGen.Generator;

[Generator]
public sealed class DtoVariantGenerator : IIncrementalGenerator
{
    private const string AttributeMetadataName = "DtoGen.Dtos.GenerateDtosAttribute";
    private const string LiteAttributeMetadataName = "DtoGen.Dtos.LiteAttribute";

    private static readonly SymbolDisplayFormat TypeNameFormat = new(
        globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Included,
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
        miscellaneousOptions:
        SymbolDisplayMiscellaneousOptions.UseSpecialTypes |
        SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier |
        SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var attributedTargets = context.SyntaxProvider.ForAttributeWithMetadataName(
            fullyQualifiedMetadataName: AttributeMetadataName,
            predicate: static (node, _) => node is MemberDeclarationSyntax,
            transform: static (generatorContext, _) => generatorContext.TargetSymbol)
            .Where(static symbol => symbol is not null);

        var analysisResults = attributedTargets
            .Select(static (symbol, _) => Analyze(symbol!))
            .Collect();

        context.RegisterSourceOutput(analysisResults, static (productionContext, results) =>
        {
            IDtoVariantEmitter[] emitters = [new PatchDtoVariantEmitter(), new LiteDtoVariantEmitter()];

            foreach (var result in results)
            {
                foreach (var diagnostic in result.Diagnostics)
                {
                    productionContext.ReportDiagnostic(diagnostic);
                }

                if (result.DtoType is null)
                {
                    continue;
                }

                foreach (var emitter in emitters)
                {
                    foreach (var generatedSource in emitter.Emit(result.DtoType))
                    {
                        productionContext.AddSource(generatedSource.HintName, generatedSource.SourceText);
                    }
                }
            }
        });
    }

    private static AnalysisResult Analyze(ISymbol symbol)
    {
        if (symbol is not INamedTypeSymbol namedType || namedType.TypeKind != TypeKind.Class)
        {
            return AnalysisResult.WithDiagnostic(
                Diagnostic.Create(
                    GeneratorDiagnostics.GenerateDtosRequiresClass,
                    symbol.Locations.FirstOrDefault(),
                    symbol.ToDisplayString()));
        }

        if (namedType.TypeParameters.Length > 0)
        {
            return AnalysisResult.WithDiagnostic(
                Diagnostic.Create(
                    GeneratorDiagnostics.GenericTypesNotSupported,
                    namedType.Locations.FirstOrDefault(),
                    namedType.ToDisplayString()));
        }

        if (namedType.ContainingType is not null)
        {
            return AnalysisResult.WithDiagnostic(
                Diagnostic.Create(
                    GeneratorDiagnostics.NestedTypesNotSupported,
                    namedType.Locations.FirstOrDefault(),
                    namedType.ToDisplayString()));
        }

        var properties = namedType
            .GetMembers()
            .OfType<IPropertySymbol>()
            .Where(static property =>
                property.DeclaredAccessibility == Accessibility.Public &&
                !property.IsStatic &&
                !property.IsIndexer &&
                property.GetMethod is not null &&
                property.SetMethod is not null &&
                property.GetMethod.DeclaredAccessibility == Accessibility.Public &&
                property.SetMethod.DeclaredAccessibility == Accessibility.Public)
            .Select(static property => new DtoPropertyModel(
                property.Name,
                property.Type.ToDisplayString(TypeNameFormat),
                property.GetAttributes().Any(static attribute => attribute.AttributeClass?.ToDisplayString() == LiteAttributeMetadataName)))
            .ToArray();

        var dtoType = new DtoTypeModel(
            namedType.ContainingNamespace.IsGlobalNamespace
                ? "DtoGen.Generated"
                : namedType.ContainingNamespace.ToDisplayString(),
            GetAccessibility(namedType.DeclaredAccessibility),
            namedType.Name,
            properties,
            namedType.Locations.FirstOrDefault());

        return AnalysisResult.WithDtoType(dtoType);
    }

    private static string GetAccessibility(Accessibility accessibility) => accessibility switch
    {
        Accessibility.Public => "public",
        Accessibility.Internal => "internal",
        _ => "internal",
    };

    private sealed class AnalysisResult
    {
        private AnalysisResult(DtoTypeModel? dtoType, IReadOnlyList<Diagnostic> diagnostics)
        {
            DtoType = dtoType;
            Diagnostics = diagnostics;
        }

        public DtoTypeModel? DtoType { get; }

        public IReadOnlyList<Diagnostic> Diagnostics { get; }

        public static AnalysisResult WithDtoType(DtoTypeModel dtoType) =>
            new(dtoType, []);

        public static AnalysisResult WithDiagnostic(Diagnostic diagnostic) =>
            new(null, [diagnostic]);
    }
}
