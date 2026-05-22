using DtoGen.Generator.Models;

namespace DtoGen.Generator.Variants;

internal interface IDtoVariantEmitter
{
    IEnumerable<GeneratedVariantSource> Emit(DtoTypeModel dtoType);
}
