namespace DtoGen.Generator.Variants;

internal sealed class GeneratedVariantSource
{
    public GeneratedVariantSource(string hintName, string sourceText)
    {
        HintName = hintName;
        SourceText = sourceText;
    }

    public string HintName { get; }

    public string SourceText { get; }
}
