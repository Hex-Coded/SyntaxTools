namespace SyntaxTools;

public readonly struct SyntaxSpan
{
    public SyntaxSpan(int start, int length, SyntaxScope scope, int priority = 0)
    {
        Start = start;
        Length = length;
        Scope = scope;
        Priority = priority;
    }

    public int Start { get; }
    public int Length { get; }
    public SyntaxScope Scope { get; }
    public int Priority { get; }
    public int EndExclusive => (int)Math.Clamp((long)Start + Length, int.MinValue, int.MaxValue);
}
