namespace DtoGen.Generator.Models;

internal sealed class DtoPropertyModel
{
    public DtoPropertyModel(string name, string typeName, bool isLite)
    {
        Name = name;
        TypeName = typeName;
        IsLite = isLite;
    }

    public string Name { get; }

    public string TypeName { get; }

    public bool IsLite { get; }
}
