namespace BlockLauncher.Core.Instances;

public abstract record CanonicalValue
{
    public sealed record Bool(bool Value) : CanonicalValue;
    public sealed record Integer(long Value) : CanonicalValue;
    public sealed record Decimal(string Value) : CanonicalValue;
    public sealed record Enum(string Value) : CanonicalValue;
    public sealed record Text(string Value) : CanonicalValue;
    public sealed record StringList(IReadOnlyList<string> Value) : CanonicalValue;
    public sealed record KeyBinding(string Value) : CanonicalValue;
    public sealed record ExternalRaw(string Value) : CanonicalValue;

    public string TypeName => this switch
    {
        Bool => "bool", Integer => "integer", Decimal => "decimal",
        Enum => "enum", Text => "text", StringList => "string_list",
        KeyBinding => "key_binding", ExternalRaw => "external_raw",
        _ => throw new ArgumentOutOfRangeException()
    };
}
