namespace DtoGen.Dtos;

public struct Optional<T>
{
    private T _value;

    public Optional(T value)
    {
        _value = value;
        HasValue = true;
    }

    public bool HasValue { get; private set; }

    public T Value
    {
        get => HasValue
            ? _value
            : throw new InvalidOperationException("No value has been set.");
        set
        {
            _value = value;
            HasValue = true;
        }
    }

    public static implicit operator Optional<T>(T value) => new(value);

    public static implicit operator T(Optional<T> optional) => optional.Value;

    public override string? ToString() => HasValue ? _value?.ToString() : string.Empty;
}
