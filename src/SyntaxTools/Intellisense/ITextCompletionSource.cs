namespace SyntaxTools.Intellisense;

/// <summary>Language-specific analysis. Implementations must not mutate the editor and must respect cancellation.</summary>
public interface ITextCompletionSource
{
    ValueTask<IReadOnlyList<TextCompletionItem>> CompleteAsync(string text, int caret, CancellationToken cancellationToken);
}

/// <summary>Optional, independently authorized source for lazy type/member or runtime-value browsing.
/// Inspecting nodes must not execute getters unless the host explicitly opts into those semantics.</summary>
public interface ITextCompletionTreeSource
{
    ValueTask<IReadOnlyList<TextCompletionItem>> GetChildrenAsync(TextCompletionItem parent, CancellationToken cancellationToken);
}
