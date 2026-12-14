namespace SyntaxTools;

public enum TextNestingStyle
{
    Delimited,
    Indentation
}

public readonly struct TextNestingEditContext
{
    public TextNestingEditContext(string text, int caret, int selectionStart, int selectionLength, int tabSize, bool insertSpacesForTab)
    {
        Text = text;
        Caret = caret;
        SelectionStart = selectionStart;
        SelectionLength = selectionLength;
        TabSize = tabSize;
        InsertSpacesForTab = insertSpacesForTab;
    }

    public string Text { get; }
    public int Caret { get; }
    public int SelectionStart { get; }
    public int SelectionLength { get; }
    public int TabSize { get; }
    public bool InsertSpacesForTab { get; }
    public string IndentUnit => InsertSpacesForTab ? new string(' ', Math.Max(1, TabSize)) : "\t";
}

public readonly struct TextNestingEditPlan
{
    public TextNestingEditPlan(int start, int length, string insertedText, int caret)
    {
        Start = start;
        Length = length;
        InsertedText = insertedText;
        Caret = caret;
    }

    public int Start { get; }
    public int Length { get; }
    public string InsertedText { get; }
    public int Caret { get; }
}

public interface ITextNestingProvider
{
    TextNestingStyle NestingStyle { get; }
    bool TryCreateNewLineEdit(TextNestingEditContext context, out TextNestingEditPlan plan);
    bool TryCreateCharacterEdit(TextNestingEditContext context, char character, out TextNestingEditPlan plan);
}
