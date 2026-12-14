using Xunit;

namespace SyntaxTools.Tests;

public sealed class SyntaxContractTests
{
    [Fact]
    public void ScopesNormalizeAndExposeTheirParent()
    {
        SyntaxScope scope = new(" Keyword . Control ");
        Assert.Equal("keyword.control", scope.Value);
        Assert.Equal(2, scope.Specificity);
        Assert.Equal(SyntaxScopes.Keyword, scope.Parent);
        Assert.True(scope.Parent.Parent.IsEmpty);
    }

    [Fact]
    public void SnapshotAndRequestPreserveRevisionAndNormalizeInput()
    {
        SyntaxClassificationRequest request = new("abc", 42, -2, 20);
        Assert.Equal(0, request.EffectiveStart);
        Assert.Equal(3, request.EffectiveLength);
        SyntaxSnapshot snapshot = new(" Example ", request.Revision, [new(0, 3, SyntaxScopes.Text), new(1, 0, SyntaxScopes.Keyword), new(0, 1, default)]);
        Assert.Equal("example", snapshot.LanguageId);
        Assert.Equal(42L, snapshot.Revision);
        Assert.Single(snapshot.Spans);
        Assert.Equal(SyntaxLanguageIds.PlainText, new SyntaxSnapshot("", 0, null).LanguageId);
    }

    [Fact]
    public void FlattenClipsSpansAndResolvesOverlapsByPriorityAndSpecificity()
    {
        SyntaxSpan[] spans = [new(-2, 12, SyntaxScopes.Text), new(2, 5, SyntaxScopes.Keyword, 1), new(3, 2, SyntaxScopes.KeywordControl, 1), new(4, 1, SyntaxScopes.String, 2)];
        IReadOnlyList<SyntaxSpan> actual = SyntaxSpanFlattener.Flatten(spans, 8);
        var expected = new[] { (0, 2, SyntaxScopes.Text, 0), (2, 1, SyntaxScopes.Keyword, 1), (3, 1, SyntaxScopes.KeywordControl, 1), (4, 1, SyntaxScopes.String, 2), (5, 2, SyntaxScopes.Keyword, 1), (7, 1, SyntaxScopes.Text, 0) };
        Assert.Equal(expected, actual.Select(span => (span.Start, span.Length, span.Scope, span.Priority)).ToArray());
    }

    [Fact]
    public void FlattenMergesAdjacentEquivalentSpansWithoutFillingGaps()
    {
        SyntaxSpan[] spans = [new(0, 2, SyntaxScopes.Text), new(2, 2, SyntaxScopes.Text), new(5, 2, SyntaxScopes.Text)];
        IReadOnlyList<SyntaxSpan> actual = SyntaxSpanFlattener.Flatten(spans, 7);
        Assert.Equal(new[] { (0, 4), (5, 2) }, actual.Select(span => (span.Start, span.Length)).ToArray());
    }
    [Fact]
    public void DefaultPaletteResolvesSpecificAndUnknownScopesWithoutAConsumerWhitelist()
    {
        Assert.Equal(SyntaxDefaultPalette.Colors["function"], SyntaxDefaultPalette.Resolve(new SyntaxScope("function.future.hlsl")));
        Assert.Equal(SyntaxDefaultPalette.Colors["variable.material"], SyntaxDefaultPalette.Resolve(new SyntaxScope("variable.material.hlsx")));
        Assert.Equal(SyntaxDefaultPalette.Colors["text"], SyntaxDefaultPalette.Resolve(new SyntaxScope("future.unknown")));
        Assert.NotEqual(SyntaxDefaultPalette.Resolve(SyntaxScopes.Function), SyntaxDefaultPalette.Resolve(SyntaxScopes.Text));
        Assert.NotEqual(SyntaxDefaultPalette.Resolve(SyntaxScopes.VariableParameter), SyntaxDefaultPalette.Resolve(new SyntaxScope("variable.material.hlsx")));
    }

    [Fact]
    public void QualifiedThemeScopesPrecedeGenericFallbacks()
    {
        IReadOnlyList<SyntaxScope> candidates = SyntaxScopeResolution.Candidates(new SyntaxScope("function.builtin.audio.hlsx"), new[] { "hlsx" });
        Assert.Equal(new[] { "function.builtin.audio.hlsx", "function.builtin.hlsx", "function.hlsx", "function.builtin.audio", "function.builtin", "function" }, candidates.Select(scope => scope.Value));
    }
}
