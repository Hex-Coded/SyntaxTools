namespace SyntaxTools;

public interface ISyntaxClassifier
{
    string LanguageId { get; }
    ValueTask<SyntaxSnapshot> ClassifyAsync(SyntaxClassificationRequest request, CancellationToken cancellationToken = default);
}
