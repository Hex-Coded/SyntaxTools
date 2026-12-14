# SyntaxTools

SyntaxTools provides language-neutral contracts and helpers for text editors. It targets .NET Standard 2.1 and has no production package or project dependencies.

- Syntax classification requests, snapshots, scopes and spans.
- Flattening overlapping syntax spans for rendering.
- Completion items, filtering and replacement edits, including optional tree inspection.
- Text nesting and indentation edit contracts.

Language integrations implement analysis and supply their own language identifiers. The host owns document edits, rendering, undo, scheduling, and runtime inspection authorization. This library does not include a parser, language implementation, editor UI, or runtime evaluator.

## Install

After the package has been published to NuGet.org:

```sh
dotnet add package SyntaxTools --version 0.1.0-preview.1
```

The package is a preview release. The build instructions below also work before publication.

## Use

Flatten potentially overlapping classifications before drawing text:

```csharp
using SyntaxTools;

SyntaxSpan[] spans =
[
    new(0, 8, SyntaxScopes.Text),
    new(0, 3, SyntaxScopes.Keyword, priority: 1)
];

IReadOnlyList<SyntaxSpan> visible = SyntaxSpanFlattener.Flatten(spans, 8);
// [0, 3): keyword; [3, 8): text
```

Create an undoable completion replacement without mutating the editor:

```csharp
using SyntaxTools.Intellisense;

TextCompletionItem item = new("member", "Member", "Member()");
TextCompletionEdit edit = TextCompletionEdit.Create(item, "obj.Mem", 7);
// Start: 4, Length: 3, Text: "Member()", Caret: 12
```

Use the returned range and caret with your editor's own edit and undo mechanism. Apply results only to the document revision they describe.

See [API guide](docs/API.md) for the contracts, offset conventions and extension points. [PackageConsumer](examples/PackageConsumer/Program.cs) is a runnable example used in package qualification.

## Build and test

Use the .NET 10 SDK. The library targets .NET Standard 2.1; the tests target .NET 10.

```sh
dotnet test SyntaxTools.sln -c Debug
dotnet test SyntaxTools.sln -c Release
```

## Qualify a package

From the repository root:

```sh
dotnet run --file tools/QualifyPackage.cs
```

The qualifier packs the project in Release, verifies the package manifest and contents, then restores and executes an independent .NET 10 example using only that package and a fresh package cache. The verified candidate is copied to `artifacts/packages/`. The qualifier does not publish anything. See [release procedure](docs/RELEASING.md) for the source audit and publishing steps.

## License

The original SyntaxTools source is licensed under the [MIT License](LICENSE). Test dependencies and build tools retain their own licenses.
