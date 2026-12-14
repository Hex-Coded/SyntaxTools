using SyntaxTools.Intellisense;
using Xunit;

namespace SyntaxTools.Tests;

public sealed class CompletionContractTests
{
    [Fact]
    public void DefaultEditReplacesOnlyThePrecedingIdentifier()
    {
        TextCompletionItem item = new("1", "Member", "Member()");
        TextCompletionEdit edit = TextCompletionEdit.Create(item, "obj.Mem", 7);
        Assert.Equal((4, 3, "Member()", 12), (edit.Start, edit.Length, edit.Text, edit.Caret));
    }

    [Fact]
    public void ExplicitEditUsesTheSuppliedRangeAndCaret()
    {
        TextCompletionItem item = new("1", "Call", "Call()") { ReplacementStart = 0, ReplacementLength = 3, InsertCaretOffset = 5 };
        TextCompletionEdit edit = TextCompletionEdit.Create(item, "cal;", 3);
        Assert.Equal((0, 3, "Call()", 5), (edit.Start, edit.Length, edit.Text, edit.Caret));
        item.ReplacementLength = 10;
        Assert.Throws<ArgumentOutOfRangeException>(() => TextCompletionEdit.Create(item, "cal;", 3));
    }

    [Fact]
    public void FilterRanksPrefixMatchesBeforeSubstringMatches()
    {
        TextCompletionItem[] items = [new("1", "SomeValue", "SomeValue"), new("2", "value", "value"), new("3", "ValueCount", "ValueCount"), new("4", "Other", "Other")];
        Assert.Equal(new[] { "2", "3", "1" }, TextCompletionResults.Filter(items, "VALUE").Select(item => item.Id).ToArray());
    }
}
