namespace SyntaxTools;

public readonly struct SyntaxClassificationRequest
{
    public SyntaxClassificationRequest(string? text, long revision, int start = 0, int length = -1)
    {
        Text = text ?? "";
        Revision = revision;
        Start = start;
        Length = length;
    }

    public string Text { get; }
    public long Revision { get; }
    public int Start { get; }
    public int Length { get; }
    public string NormalizedText => Text ?? "";
    public int EffectiveStart => Math.Clamp(Start, 0, NormalizedText.Length);
    public int EffectiveLength => Length < 0 ? NormalizedText.Length - EffectiveStart : Math.Clamp(Length, 0, NormalizedText.Length - EffectiveStart);
}
