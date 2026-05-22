using System.Reflection;
using DtoGen.Dtos;

namespace DtoGen.Generator;

public sealed class DtoAssemblyReaderPlaceholder
{
    public Assembly DtoAssembly => typeof(PersonDto).Assembly;

    public IReadOnlyList<Type> GetExportedDtoTypes()
    {
        return DtoAssembly
            .GetExportedTypes()
            .Where(type => type.IsClass && type.Namespace == typeof(PersonDto).Namespace)
            .OrderBy(type => type.Name)
            .ToArray();
    }
}
