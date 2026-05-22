using System.Collections.Immutable;
using DtoGen.Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var tests = new (string Name, Action Run)[]
{
    ("Annotated DTO emits patch type in same namespace", EmitsPatchTypeInSameNamespace),
    ("Patch properties use Optional wrappers", WrapsPropertiesInOptional),
    ("Lite properties emit Lite read DTO", EmitsLiteDtoFromTaggedProperties),
    ("Lite DTO is skipped when no properties are tagged", SkipsLiteDtoWhenNoPropertiesAreTagged),
    ("Unannotated DTO does not emit variants", SkipsUnannotatedTypes),
    ("Unsupported properties are excluded", ExcludesUnsupportedProperties),
    ("Multiple DTOs generate deterministically", GeneratesMultipleDtosDeterministically),
    ("Unsupported targets produce diagnostics", ReportsDiagnosticsForUnsupportedTargets),
};

var failures = new List<string>();

foreach (var (name, run) in tests)
{
    try
    {
        run();
        Console.WriteLine($"PASS {name}");
    }
    catch (Exception ex)
    {
        failures.Add($"{name}: {ex.Message}");
        Console.Error.WriteLine($"FAIL {name}");
        Console.Error.WriteLine(ex.Message);
    }
}

if (failures.Count > 0)
{
    Console.Error.WriteLine();
    Console.Error.WriteLine("Test failures:");
    foreach (var failure in failures)
    {
        Console.Error.WriteLine($" - {failure}");
    }

    Environment.Exit(1);
}

return;

static void EmitsPatchTypeInSameNamespace()
{
    var result = RunGenerator("""
        namespace DtoGen.Dtos;

        [System.AttributeUsage(System.AttributeTargets.All)]
        public sealed class GenerateDtosAttribute : System.Attribute {}

        [System.AttributeUsage(System.AttributeTargets.Property)]
        public sealed class LiteAttribute : System.Attribute {}

        public struct Optional<T> {}

        [GenerateDtos]
        public class PersonDto
        {
            public int Id { get; set; }
        }
        """);

    AssertEqual(1, result.GeneratedSources.Count, "Expected one generated source.");
    var generated = result.GeneratedSources[0];
    AssertContains("namespace DtoGen.Dtos", generated, "Generated type should stay in the source namespace.");
    AssertContains("public sealed class PatchPersonDto", generated, "Generated type name mismatch.");
}

static void WrapsPropertiesInOptional()
{
    var result = RunGenerator("""
        #nullable enable
        namespace DtoGen.Dtos;

        [System.AttributeUsage(System.AttributeTargets.All)]
        public sealed class GenerateDtosAttribute : System.Attribute {}

        [System.AttributeUsage(System.AttributeTargets.Property)]
        public sealed class LiteAttribute : System.Attribute {}

        public struct Optional<T> {}

        [GenerateDtos]
        public class PersonDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? Email { get; set; }
        }
        """);

    var generated = Single(result.GeneratedSources);
    AssertContains("global::DtoGen.Dtos.Optional<int> Id", generated, "Value types should be wrapped.");
    AssertContains("global::DtoGen.Dtos.Optional<string> Name", generated, "Reference types should be wrapped.");
    AssertContains("global::DtoGen.Dtos.Optional<string?> Email", generated, "Nullable reference annotations should be preserved.");
}

static void EmitsLiteDtoFromTaggedProperties()
{
    var result = RunGenerator("""
        #nullable enable
        namespace DtoGen.Dtos;

        [System.AttributeUsage(System.AttributeTargets.All)]
        public sealed class GenerateDtosAttribute : System.Attribute {}

        [System.AttributeUsage(System.AttributeTargets.Property)]
        public sealed class LiteAttribute : System.Attribute {}

        public struct Optional<T> {}

        [GenerateDtos]
        public class PersonDto
        {
            [Lite]
            public int Id { get; set; }

            public string Name { get; set; } = string.Empty;

            [Lite]
            public string? Email { get; set; }
        }
        """);

    AssertEqual(2, result.GeneratedSources.Count, "Expected patch and lite generated sources.");
    var liteGenerated = Single(result.GeneratedSources.Where(static source => source.Contains("LitePersonDto", StringComparison.Ordinal)).ToArray());
    AssertContains("public sealed class LitePersonDto", liteGenerated, "Generated lite type name mismatch.");
    AssertContains("public int Id { get; set; }", liteGenerated, "Lite property should keep original type.");
    AssertContains("public string? Email { get; set; }", liteGenerated, "Lite DTO should preserve nullable annotations.");
    AssertDoesNotContain("Name", liteGenerated, "Non-lite properties should be excluded from Lite DTO.");
    AssertDoesNotContain("Optional<", liteGenerated, "Lite DTO should be a read DTO, not a patch DTO.");
}

static void SkipsLiteDtoWhenNoPropertiesAreTagged()
{
    var result = RunGenerator("""
        namespace DtoGen.Dtos;

        [System.AttributeUsage(System.AttributeTargets.All)]
        public sealed class GenerateDtosAttribute : System.Attribute {}

        [System.AttributeUsage(System.AttributeTargets.Property)]
        public sealed class LiteAttribute : System.Attribute {}

        public struct Optional<T> {}

        [GenerateDtos]
        public class PersonDto
        {
            public int Id { get; set; }
        }
        """);

    AssertEqual(1, result.GeneratedSources.Count, "Expected only patch DTO when no lite properties are tagged.");
    AssertDoesNotContain("LitePersonDto", string.Join(Environment.NewLine, result.GeneratedSources), "Lite DTO should not be generated.");
}

static void SkipsUnannotatedTypes()
{
    var result = RunGenerator("""
        namespace DtoGen.Dtos;

        [System.AttributeUsage(System.AttributeTargets.All)]
        public sealed class GenerateDtosAttribute : System.Attribute {}

        [System.AttributeUsage(System.AttributeTargets.Property)]
        public sealed class LiteAttribute : System.Attribute {}

        public struct Optional<T> {}

        public class PersonDto
        {
            public int Id { get; set; }
        }
        """);

    AssertEqual(0, result.GeneratedSources.Count, "Unannotated types should not generate patch DTOs.");
}

static void ExcludesUnsupportedProperties()
{
    var result = RunGenerator("""
        namespace DtoGen.Dtos;

        [System.AttributeUsage(System.AttributeTargets.All)]
        public sealed class GenerateDtosAttribute : System.Attribute {}

        [System.AttributeUsage(System.AttributeTargets.Property)]
        public sealed class LiteAttribute : System.Attribute {}

        public struct Optional<T> {}

        [GenerateDtos]
        public class PersonDto
        {
            public int Id { get; set; }
            public static int GlobalCount { get; set; }
            public int ReadOnly => 42;
            public int this[int index]
            {
                get => index;
                set {}
            }
        }
        """);

    var generated = Single(result.GeneratedSources);
    AssertContains("Optional<int> Id", generated, "Settable properties should be included.");
    AssertDoesNotContain("GlobalCount", generated, "Static properties should be excluded.");
    AssertDoesNotContain("ReadOnly", generated, "Read-only properties should be excluded.");
    AssertDoesNotContain("this[", generated, "Indexers should be excluded.");
}

static void GeneratesMultipleDtosDeterministically()
{
    var result = RunGenerator("""
        namespace DtoGen.Dtos;

        [System.AttributeUsage(System.AttributeTargets.All)]
        public sealed class GenerateDtosAttribute : System.Attribute {}

        [System.AttributeUsage(System.AttributeTargets.Property)]
        public sealed class LiteAttribute : System.Attribute {}

        public struct Optional<T> {}

        [GenerateDtos]
        public class PersonDto
        {
            public int Id { get; set; }
        }

        [GenerateDtos]
        internal class OrderDto
        {
            [Lite]
            public string Number { get; set; } = string.Empty;
        }
        """);

    var hintNames = result.HintNames.OrderBy(static value => value, StringComparer.Ordinal).ToArray();
    AssertEqual(3, hintNames.Length, "Expected patch DTO per source DTO and one lite DTO.");
    AssertEqual("DtoGen.Dtos.LiteOrderDto.g.cs", hintNames[0], "Unexpected hint name ordering.");
    AssertEqual("DtoGen.Dtos.PatchOrderDto.g.cs", hintNames[1], "Unexpected hint name ordering.");
    AssertEqual("DtoGen.Dtos.PatchPersonDto.g.cs", hintNames[2], "Unexpected hint name ordering.");
}

static void ReportsDiagnosticsForUnsupportedTargets()
{
    var result = RunGenerator("""
        namespace DtoGen.Dtos;

        [System.AttributeUsage(System.AttributeTargets.All)]
        public sealed class GenerateDtosAttribute : System.Attribute {}

        [System.AttributeUsage(System.AttributeTargets.Property)]
        public sealed class LiteAttribute : System.Attribute {}

        public struct Optional<T> {}

        public class Container
        {
            [GenerateDtos]
            public class NestedDto
            {
                public int Id { get; set; }
            }
        }

        [GenerateDtos]
        public class GenericDto<T>
        {
            public T Value { get; set; } = default!;
        }

        public class MisusedAttributeTarget
        {
            [GenerateDtos]
            public void Build() {}
        }
        """);

    var ids = result.Diagnostics.Select(static diagnostic => diagnostic.Id).OrderBy(static id => id, StringComparer.Ordinal).ToArray();
    AssertEqual(3, ids.Length, "Expected one diagnostic for each unsupported use.");
    AssertEqual("DTOGEN001", ids[0], "Missing invalid target diagnostic.");
    AssertEqual("DTOGEN002", ids[1], "Missing generic type diagnostic.");
    AssertEqual("DTOGEN003", ids[2], "Missing nested type diagnostic.");
}

static GeneratorRunResult RunGenerator(string source)
{
    var syntaxTree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Preview));
    var references = new[]
    {
        MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
        MetadataReference.CreateFromFile(typeof(Attribute).Assembly.Location),
        MetadataReference.CreateFromFile(typeof(Console).Assembly.Location),
        MetadataReference.CreateFromFile(typeof(Enumerable).Assembly.Location),
    };

    var compilation = CSharpCompilation.Create(
        assemblyName: "DtoGen.Tests",
        syntaxTrees: [syntaxTree],
        references: references,
        options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

    IIncrementalGenerator generator = new DtoVariantGenerator();
    GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);
    driver = driver.RunGenerators(compilation);

    var runResult = driver.GetRunResult();
    var generatedSources = runResult.GeneratedTrees.Select(static tree => tree.ToString()).ToArray();
    var hintNames = runResult.Results.SelectMany(static result => result.GeneratedSources).Select(static source => source.HintName).ToArray();
    var diagnostics = runResult.Diagnostics;

    return new GeneratorRunResult(generatedSources, hintNames, diagnostics);
}

static string Single(IReadOnlyList<string> values)
{
    AssertEqual(1, values.Count, "Expected exactly one item.");
    return values[0];
}

static void AssertContains(string expected, string actual, string message)
{
    if (!actual.Contains(expected, StringComparison.Ordinal))
    {
        throw new InvalidOperationException($"{message} Expected to find '{expected}'.");
    }
}

static void AssertDoesNotContain(string unexpected, string actual, string message)
{
    if (actual.Contains(unexpected, StringComparison.Ordinal))
    {
        throw new InvalidOperationException($"{message} Found unexpected '{unexpected}'.");
    }
}

static void AssertEqual<T>(T expected, T actual, string message)
    where T : notnull
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"{message} Expected '{expected}' but got '{actual}'.");
    }
}

internal sealed record GeneratorRunResult(
    IReadOnlyList<string> GeneratedSources,
    IReadOnlyList<string> HintNames,
    ImmutableArray<Diagnostic> Diagnostics);
