# Release procedure

The first publication candidate is `0.1.0-preview.1`. TextSyntax.Core was used privately before the rename. SyntaxTools has a new package ID, assembly and namespace, with unchanged production behavior. Do not overwrite a published package version.

## Before making the repository public

- Review the tracked files with `git ls-files`. Only source, tests, documentation, examples, build configuration and project metadata belong in the repository. Do not commit `bin`, `obj`, `artifacts`, `.vs`, package caches, credentials or machine-local files.
- Review the complete existing Git history for private paths, code, credentials and other material that should not be published. If in doubt, use a new clean repository containing only reviewed files. This package does not rewrite history.
- Confirm that the repository remote is the intended public repository. The SDK can derive repository metadata from the Git remote; check the actual nuspec before publishing.
- Confirm first-party ownership and the MIT attribution. No production packages are referenced. The xUnit and test SDK dependencies remain test-only and must not appear in the release package.
- Check that the intended NuGet.org package ID is available to your account. The existence or ownership of the package has not been established by these local tests.

## Qualification

Run these commands from the root using .NET 10:

```sh
dotnet restore SyntaxTools.sln --configfile NuGet.Config --force-evaluate -p:NuGetAudit=true -p:NuGetAuditMode=all -warnaserror:NU1900,NU1901,NU1902,NU1903,NU1904,NU1905
dotnet test SyntaxTools.sln -c Debug --no-restore
dotnet test SyntaxTools.sln -c Release --no-restore
dotnet run --file tools/QualifyPackage.cs
```

The qualifier checks the candidate's identity, dependency list, MIT expression, README and license files, and the exact library path. It restores and runs an isolated consumer from a temporary local-only feed with a new cache and checks that the cached bytes match the candidate. The consumer targets .NET 10; this is not a runtime test of every .NET Standard 2.1-compatible host. Windows and Linux CI must both pass before release.

Only a successful invocation produces a qualified candidate at `artifacts/packages/SyntaxTools.0.1.0-preview.1.nupkg`. An earlier successful candidate may still exist if a later invocation fails; do not publish after a failed run. The tool prints the candidate SHA-256 for review.

## Publish

After the GitHub repository and NuGet package ownership have been confirmed, publish the exact qualified archive through your NuGet.org account. The workflow is deliberately build/test only and holds no publishing secrets. Review the package listing, license and README after publication, and confirm a clean consumer can restore that exact version from NuGet.org. Tag the matching source revision `v0.1.0-preview.1` and create the corresponding GitHub release. Never upload changed contents under an existing version.

HLSX can qualify privately against the exact local SyntaxTools package. Switch the public feed only after the package is published and verified. Source-mode consumers must migrate their project references and namespace imports.
