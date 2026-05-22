namespace DtoGen.Generator.Models;

internal sealed class DtoPropertyModel
{
    public DtoPropertyModel(string name, string typeName)
    {
        Name = name;
        TypeName = typeName;
    }

    public string Name { get; }

    public string TypeName { get; }
}
