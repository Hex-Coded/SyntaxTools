namespace SyntaxTools.Intellisense;

/// <summary>Validated edit applied by a host through its editor's undoable replacement API.</summary>
public readonly struct TextCompletionEdit
{
    public TextCompletionEdit(int start, int length, string text, int caret)
    {
        Start = start;
        Length = length;
        Text = text;
        Caret = caret;
    }

    public int Start { get; }
    public int Length { get; }
    public string Text { get; }
    public int Caret { get; }

    public static TextCompletionEdit Create(TextCompletionItem item, string source, int caret)
    {
        if(item == null) throw new ArgumentNullException(nameof(item));
        if(source == null) throw new ArgumentNullException(nameof(source));
        if(caret < 0 || caret > source.Length) throw new ArgumentOutOfRangeException(nameof(caret));
        int start = item.ReplacementStart;
        if(start < 0)
        {
            start = caret;
            while(start > 0 && (char.IsLetterOrDigit(source[start - 1]) || source[start - 1] == '_')) start--;
        }
        if(start > source.Length) throw new ArgumentOutOfRangeException(nameof(item), "Replacement start exceeds the document.");
        int length = item.ReplacementLength >= 0 ? item.ReplacementLength : caret - start;
        if(length < 0 || length > source.Length - start) throw new ArgumentOutOfRangeException(nameof(item), "Replacement range exceeds the document.");
        string insert = item.InsertText;
        int offset = item.InsertCaretOffset < 0 ? insert.Length : Math.Min(Math.Max(item.InsertCaretOffset, 0), insert.Length);
        return new TextCompletionEdit(start, length, insert, start + offset);
    }
}
