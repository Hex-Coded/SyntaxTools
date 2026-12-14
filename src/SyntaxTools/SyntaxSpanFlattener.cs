namespace SyntaxTools;

public static class SyntaxSpanFlattener
{
    public static IReadOnlyList<SyntaxSpan> Flatten(IReadOnlyList<SyntaxSpan>? source, int textLength)
    {
        if(source == null || source.Count == 0 || textLength <= 0)
            return Array.Empty<SyntaxSpan>();

        List<SyntaxSpan> spans = new(source.Count);
        for(int i = 0; i < source.Count; i++)
        {
            SyntaxSpan span = source[i];
            int start = Math.Clamp(span.Start, 0, textLength);
            int end = Math.Clamp(span.EndExclusive, start, textLength);
            if(end > start && !span.Scope.IsEmpty)
                spans.Add(new SyntaxSpan(start, end - start, span.Scope, span.Priority));
        }
        if(spans.Count == 0)
            return Array.Empty<SyntaxSpan>();

        List<SyntaxSpanEvent> events = new(spans.Count * 2);
        for(int i = 0; i < spans.Count; i++)
        {
            events.Add(new SyntaxSpanEvent(spans[i].Start, true, i));
            events.Add(new SyntaxSpanEvent(spans[i].EndExclusive, false, i));
        }
        events.Sort(static (a, b) =>
        {
            int position = a.Position.CompareTo(b.Position);
            if(position != 0)
                return position;
            if(a.IsStart == b.IsStart)
                return a.SpanIndex.CompareTo(b.SpanIndex);
            return a.IsStart ? 1 : -1;
        });

        HashSet<int> active = [];
        List<SyntaxSpan> output = [];
        int cursor = events[0].Position;
        int eventIndex = 0;
        while(eventIndex < events.Count)
        {
            int position = events[eventIndex].Position;
            if(position > cursor && active.Count > 0)
            {
                int bestIndex = -1;
                SyntaxSpan best = default;
                foreach(int index in active)
                {
                    SyntaxSpan candidate = spans[index];
                    if(bestIndex < 0 || IsBetter(candidate, index, best, bestIndex))
                    {
                        bestIndex = index;
                        best = candidate;
                    }
                }
                AppendMerged(output, new SyntaxSpan(cursor, position - cursor, best.Scope, best.Priority));
            }

            while(eventIndex < events.Count && events[eventIndex].Position == position && !events[eventIndex].IsStart)
            {
                _ = active.Remove(events[eventIndex].SpanIndex);
                eventIndex++;
            }
            while(eventIndex < events.Count && events[eventIndex].Position == position && events[eventIndex].IsStart)
            {
                _ = active.Add(events[eventIndex].SpanIndex);
                eventIndex++;
            }
            cursor = position;
        }
        return output;
    }

    static bool IsBetter(in SyntaxSpan candidate, int candidateIndex, in SyntaxSpan current, int currentIndex)
    {
        if(candidate.Priority != current.Priority)
            return candidate.Priority > current.Priority;
        if(candidate.Scope.Specificity != current.Scope.Specificity)
            return candidate.Scope.Specificity > current.Scope.Specificity;
        if(candidate.Length != current.Length)
            return candidate.Length < current.Length;
        return candidateIndex > currentIndex;
    }

    static void AppendMerged(List<SyntaxSpan> output, SyntaxSpan span)
    {
        if(output.Count > 0)
        {
            SyntaxSpan previous = output[^1];
            if(previous.EndExclusive == span.Start && previous.Scope == span.Scope && previous.Priority == span.Priority)
            {
                output[^1] = new SyntaxSpan(previous.Start, span.EndExclusive - previous.Start, previous.Scope, previous.Priority);
                return;
            }
        }
        output.Add(span);
    }
}
