using SyntaxTools;
using SyntaxTools.Intellisense;

const string source = "obj.Mem";
ISyntaxClassifier classifier = new ExampleClassifier();
SyntaxSnapshot snapshot = await classifier.ClassifyAsync(new SyntaxClassificationRequest(source, 42));
IReadOnlyList<SyntaxSpan> visible = SyntaxSpanFlattener.Flatten(snapshot.Spans, source.Length);
Require(snapshot.LanguageId == "example" && snapshot.Revision == 42, "Snapshot identity");
Require(visible.Count == 2 && visible[0].Start == 0 && visible[0].Length == 3 && visible[0].Scope == SyntaxScopes.Identifier && visible[1].Start == 3 && visible[1].Length == 4 && visible[1].Scope == SyntaxScopes.Text, "Flattened spans");

TextCompletionItem item = new("member", "Member", "Member()");
IReadOnlyList<TextCompletionItem> matches = TextCompletionResults.Filter([new("other", "Other", "Other"), item], "mem");
Require(matches.Count == 1 && ReferenceEquals(matches[0], item), "Completion filtering");
TextCompletionEdit edit = TextCompletionEdit.Create(matches[0], source, source.Length);
string updated = source.Remove(edit.Start, edit.Length).Insert(edit.Start, edit.Text);
Require(updated == "obj.Member()" && edit.Caret == updated.Length, "Completion replacement");

TextNestingEditContext nesting = new(updated, edit.Caret, edit.Caret, 0, 4, true);
Require(nesting.IndentUnit == "    ", "Nesting settings");
Console.WriteLine("Package-only consumer passed.");

static void Require(bool condition, string description)
{
    if(!condition) throw new InvalidOperationException(description + " failed.");
}

sealed class ExampleClassifier : ISyntaxClassifier
{
    public string LanguageId => "example";

    public ValueTask<SyntaxSnapshot> ClassifyAsync(SyntaxClassificationRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SyntaxSpan[] spans = [new(0, request.NormalizedText.Length, SyntaxScopes.Text), new(0, 3, SyntaxScopes.Identifier, 1)];
        return new ValueTask<SyntaxSnapshot>(new SyntaxSnapshot(LanguageId, request.Revision, spans));
    }
}
