# API guide

All public contracts are in `SyntaxTools` and `SyntaxTools.Intellisense`. No types depend on a particular language, UI toolkit or document model.

## Syntax classification (`SyntaxTools`)

| Type | Responsibility |
| --- | --- |
| `ISyntaxClassifier` | Supplies a language ID and asynchronously classifies a request. Implementations belong to the language integration. |
| `SyntaxClassificationRequest` | Text, revision and optional requested range. `NormalizedText`, `EffectiveStart` and `EffectiveLength` normalize/clamp the input. A negative length means the remaining text. |
| `SyntaxSnapshot` | Language ID, revision and spans. Normalizes the ID (blank becomes `plain`) and drops empty scopes and nonpositive lengths. It does not clip or flatten spans. |
| `SyntaxSpan` | Absolute start, length, scope and priority. `EndExclusive` saturates to the range of `int`. |
| `SyntaxScope` | Dot-separated, normalized lowercase scope with parent and specificity. |
| `SyntaxScopes` | Shared scope values, e.g. `Keyword`, `KeywordControl`, `Type`, `Number`, `CommentLine`. Integrations may create custom scopes. |
| `SyntaxLanguageIds` | Neutral `PlainText` identifier (`"plain"`). Adapters define their own language IDs. |
| `SyntaxDefaultPalette` | Shared read-only dark foreground palette and hierarchical scope fallback. Hosts may override colors without changing language classifications. |
| `SyntaxScopeResolution` | Orders exact and inherited scopes for theme overlays. Hosts can supply their own language suffixes. |
| `SyntaxSpanFlattener` | Converts potentially overlapping spans into ordered, nonoverlapping spans for rendering. |

Coordinates are zero-based UTF-16 code-unit offsets into the supplied .NET string (not byte offsets or Unicode scalar indices). Ranges are half-open. A classifier can use the requested range, but returned span coordinates refer to the original document. The contract does not require incremental classification; the host and adapter decide how to schedule and cache it.

```csharp
using SyntaxTools;

public sealed class ExampleClassifier : ISyntaxClassifier
{
    public string LanguageId => "example";

    public ValueTask<SyntaxSnapshot> ClassifyAsync(SyntaxClassificationRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SyntaxSpan[] spans = [new(request.EffectiveStart, request.EffectiveLength, SyntaxScopes.Text)];
        return new ValueTask<SyntaxSnapshot>(new SyntaxSnapshot(LanguageId, request.Revision, spans));
    }
}
```

The example classifies the requested range as plain text under its own language ID. An actual adapter supplies its own lexical or semantic classifications. The host must discard obsolete revisions and handle cancellation.

### Overlap precedence

`SyntaxSpanFlattener.Flatten` clips spans to the document length and ignores empty spans/scopes. Where multiple spans overlap, the winner is selected in this order:

1. Higher priority.
2. More specific scope (more dot-separated components).
3. Shorter clipped span.
4. Later input span.

Adjacent winning segments with equal scope and priority are merged. Gaps are left unclassified. The host chooses how to render gaps and resolve scope names to styles.

A default `SyntaxScope` and a constructed empty scope both report `IsEmpty`, but their underlying `Value` differs (`null` versus an empty string), so do not assume the two compare equal. Use `IsEmpty` to check for an absent scope.

## Completion (`SyntaxTools.Intellisense`)

| Type | Responsibility |
| --- | --- |
| `ITextCompletionSource` | Asynchronously supplies completion items for text and a caret. |
| `ITextCompletionTreeSource` | Optional asynchronous expansion of a parent item into children. |
| `TextCompletionItem` | Snapshot-scoped ID, display label, insertion text, kind, detail, documentation, expandability and optional annotation spans. |
| `TextCompletionResults` | Case-insensitive label filtering, with prefix matches before substring matches; preserves order within each group. |
| `TextCompletionEdit` | Replacement range, inserted text and resulting absolute caret. |

An item can supply `ReplacementStart` and `ReplacementLength` explicitly. A negative start scans backward from the caret over letters, digits and underscores; a negative length uses the range between the chosen start and the caret. `InsertCaretOffset` is relative to the inserted text; negative means its end. `TextCompletionEdit.Create` validates the replacement range and clamps a nonnegative caret offset to the insertion length. It does not modify the source. Direct construction of `TextCompletionEdit` does not perform those checks.

`LabelAnnotations` and `DetailAnnotations` use offsets relative to their respective strings. IDs identify items within a completion snapshot, not globally. Providers must respect cancellation and must not mutate the editor. Expansion is optional; runtime evaluation or getter execution requires explicit host authorization. The completion contract does not itself enforce that authorization.

## Nesting and indentation (`SyntaxTools`)

| Type | Responsibility |
| --- | --- |
| `TextNestingStyle` | Distinguishes delimited and indentation-based nesting. |
| `TextNestingEditContext` | Text, caret, selection and tab settings for a proposed edit. `IndentUnit` supplies a tab or at least one space. |
| `TextNestingEditPlan` | Proposed replacement range, inserted text and absolute resulting caret. |
| `ITextNestingProvider` | Optional newline and character edit planning. Returns `false` when the provider does not handle the gesture. |

The provider calculates an edit; the host validates its range against the current document, applies it using its normal undoable edit path and updates the caret. Nesting plans are not automatically validated by the library.

## Integration boundaries

- Language integrations own classifiers, completion sources, nesting providers and language IDs.
- Hosts own the document, rendering, theme resolution, undo, cancellation scheduling and authorization.
- The library provides shared data and algorithms, not a language grammar or a runtime security boundary.

The API is deliberately small. This is a preview release, and changes should preserve existing consumers where possible.
