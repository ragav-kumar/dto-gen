using Microsoft.CodeAnalysis;

namespace DtoGen.Generator.Diagnostics;

internal static class GeneratorDiagnostics
{
    public static readonly DiagnosticDescriptor GenerateDtosRequiresClass = new(
        id: "DTOGEN001",
        title: "GenerateDtos can only be applied to classes",
        messageFormat: "[GenerateDtos] can only be applied to classes. '{0}' is not a class.",
        category: "DtoGen",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor GenericTypesNotSupported = new(
        id: "DTOGEN002",
        title: "Generic DTOs are not supported",
        messageFormat: "The DTO type '{0}' is generic. Generic DTOs are not supported by this generator version.",
        category: "DtoGen",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor NestedTypesNotSupported = new(
        id: "DTOGEN003",
        title: "Nested DTOs are not supported",
        messageFormat: "The DTO type '{0}' is nested. Nested DTOs are not supported by this generator version.",
        category: "DtoGen",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);
}
