namespace SyntaxTools;

public sealed class SyntaxSnapshot
{
    public SyntaxSnapshot(string languageId, long revision, IEnumerable<SyntaxSpan>? spans)
    {
        LanguageId = string.IsNullOrWhiteSpace(languageId) ? SyntaxLanguageIds.PlainText : languageId.Trim().ToLowerInvariant();
        Revision = revision;
        Spans = (spans ?? []).Where(static span => span.Length > 0 && !span.Scope.IsEmpty).ToArray();
    }

    public string LanguageId { get; }
    public long Revision { get; }
    public IReadOnlyList<SyntaxSpan> Spans { get; }
}
