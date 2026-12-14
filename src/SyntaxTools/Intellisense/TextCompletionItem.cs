namespace SyntaxTools.Intellisense;

/// <summary>Language-neutral completion or inspectable symbol. Identity is scoped to one completion snapshot.
/// No runtime object/value is retained by this presentation contract.</summary>
public sealed class TextCompletionItem
{
    public TextCompletionItem(string id, string label, string insertText, string kind = "", string detail = "", string documentation = "", bool canExpand = false)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Label = label ?? throw new ArgumentNullException(nameof(label));
        InsertText = insertText ?? throw new ArgumentNullException(nameof(insertText));
        Kind = kind ?? "";
        Detail = detail ?? "";
        Documentation = documentation ?? "";
        CanExpand = canExpand;
    }

    public string Id { get; }
    public string Label { get; }
    public string InsertText { get; }
    public string Kind { get; }
    public string Detail { get; }
    public string Documentation { get; }
    public bool CanExpand { get; }
    /// <summary>Optional language-supplied semantic spans, relative to Label and Detail respectively.</summary>
    public IReadOnlyList<SyntaxSpan> LabelAnnotations { get; set; } = Array.Empty<SyntaxSpan>();
    public IReadOnlyList<SyntaxSpan> DetailAnnotations { get; set; } = Array.Empty<SyntaxSpan>();
    /// <summary>Absolute edit range; -1 replaces the preceding identifier.</summary>
    public int ReplacementStart { get; set; } = -1;
    public int ReplacementLength { get; set; } = -1;
    /// <summary>Offset within inserted text; -1 positions the caret at its end.</summary>
    public int InsertCaretOffset { get; set; } = -1;
}
