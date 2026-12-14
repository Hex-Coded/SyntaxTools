namespace SyntaxTools;

internal readonly struct SyntaxSpanEvent
{
    public SyntaxSpanEvent(int position, bool isStart, int spanIndex)
    {
        Position = position;
        IsStart = isStart;
        SpanIndex = spanIndex;
    }

    public int Position { get; }
    public bool IsStart { get; }
    public int SpanIndex { get; }
}
