namespace SyntaxTools;

public readonly struct SyntaxScope : IEquatable<SyntaxScope>
{
    public SyntaxScope(string? value)
    {
        Value = Normalize(value);
    }

    public string Value { get; }
    public bool IsEmpty => string.IsNullOrEmpty(Value);
    public int Specificity
    {
        get
        {
            if(IsEmpty)
                return 0;
            int count = 1;
            for(int i = 0; i < Value.Length; i++)
                if(Value[i] == '.')
                    count++;
            return count;
        }
    }

    public SyntaxScope Parent
    {
        get
        {
            if(IsEmpty)
                return default;
            int dot = Value.LastIndexOf('.');
            return dot <= 0 ? default : new SyntaxScope(Value[..dot]);
        }
    }

    public bool Equals(SyntaxScope other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
    public override bool Equals(object? obj) => obj is SyntaxScope other && Equals(other);
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? "");
    public static bool operator ==(SyntaxScope left, SyntaxScope right) => left.Equals(right);
    public static bool operator !=(SyntaxScope left, SyntaxScope right) => !left.Equals(right);
    public override string ToString() => Value ?? "";

    static string Normalize(string? value)
    {
        if(string.IsNullOrWhiteSpace(value))
            return "";
        string[] rawParts = value.Trim().Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
        List<string> parts = new(rawParts.Length);
        for(int i = 0; i < rawParts.Length; i++)
        {
            string part = rawParts[i].Trim();
            if(part.Length > 0)
                parts.Add(part);
        }
        return string.Join(".", parts).ToLowerInvariant();
    }
}
