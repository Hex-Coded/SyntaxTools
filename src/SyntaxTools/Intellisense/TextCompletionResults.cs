namespace SyntaxTools.Intellisense;

/// <summary>Pure helpers shared by all language adapters and by the popup.</summary>
public static class TextCompletionResults
{
    public static IReadOnlyList<TextCompletionItem> Filter(IEnumerable<TextCompletionItem> source, string? query)
    {
        if(source == null) throw new ArgumentNullException(nameof(source));
        query ??= "";
        if(query.Length == 0) return source.ToArray();
        List<TextCompletionItem> prefix = [];
        List<TextCompletionItem> contains = [];
        foreach(TextCompletionItem item in source)
        {
            if(item.Label.StartsWith(query, StringComparison.OrdinalIgnoreCase)) prefix.Add(item);
            else if(item.Label.Contains(query, StringComparison.OrdinalIgnoreCase)) contains.Add(item);
        }
        prefix.AddRange(contains);
        return prefix;
    }
}
