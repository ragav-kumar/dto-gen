using Microsoft.CodeAnalysis;

namespace DtoGen.Generator.Models;

internal sealed class DtoTypeModel
{
    public DtoTypeModel(
        string @namespace,
        string accessibility,
        string originalName,
        IReadOnlyList<DtoPropertyModel> properties,
        Location? location)
    {
        Namespace = @namespace;
        Accessibility = accessibility;
        OriginalName = originalName;
        Properties = properties;
        Location = location;
    }

    public string Namespace { get; }

    public string Accessibility { get; }

    public string OriginalName { get; }

    public IReadOnlyList<DtoPropertyModel> Properties { get; }

    public Location? Location { get; }
}
