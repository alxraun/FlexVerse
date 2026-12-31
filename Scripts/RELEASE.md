# FlexVerse release guide

## One-time setup

- Merge the workflow and tests into the default branch of `alxraun/FlexVerse`.
- Create the GitHub Actions environment `nuget`. Restrict deployments to release
  tags matching `v*` and add the environment secret `NUGET_USER` with value
  `alxraun`. Protect tag creation and workflow changes.
- In [NuGet Trusted Publishing](https://www.nuget.org/account/trustedpublishing),
  trust owner `alxraun`, repository `FlexVerse`, workflow `publish-nuget.yml`
  and environment `nuget`. Limit the scope to `FlexVerse`. Allow a new package
  for the first push and new versions thereafter. Check the policy is active
  before publishing. No permanent API key is required.
- Configure RimWorldHarness, the .NET SDK from global.json, uv, Git and gh.
  Use origin for the GitHub repository and authenticate gh with write access.

## Local verification

```sh
uv run Scripts/release.py 0.1.0-alpha.1 --dry-run
uv run Scripts/test.py --no-window -m distribution Tests/distribution
```

Shared uses a reference assembly in NuGet and a woven runtime in the Workshop
ZIP. The SDK's strict API compatibility check compares their public contracts
during packaging and again on the final archives. Embedded ships a versioned
runtime without a Verse.Mod entry point.

The dry run builds Release, runs xUnit and the offline package checks, and
writes the Workshop ZIP, NuGet package, SHA-256 checksums and commit ID into
`artifacts/v0.1.0-alpha.1/`. It never records test evidence. A dirty checkout
produces a local preview only. The second command also runs the game with
temporary profiles. The normal test command excludes distribution tests.

## Publish from a clean checkout of origin/main

```sh
uv run Scripts/release.py 0.1.0-alpha.1
```

This runs xUnit, offline checks, the live package matrix, and the default game
suite plus widgets (performance excluded) before pushing the tag. It downloads
the draft assets to verify them before making the release public. GitHub
Actions then pushes that exact package to NuGet and checks the gallery
contents and both consumer builds. Confirm both jobs passed and review the
first NuGet listing. Publish the ZIP contents to Workshop separately and
verify installation and updates with Steam.

Use `--draft` to stop before publication. Use `--resume` with the same version
and unchanged local artifacts to finish a draft or retry an interrupted upload.
After all release tests pass, the script records the version, commit and
artifact hashes in a local `tests.json`. If an upload fails, the record survives.
On `--resume`, matching files skip xUnit and pytest. The script still checks
the tag, local checksums, API compatibility and downloaded draft assets.
Missing or unreadable records trigger the full test suite. A changed commit
or mismatched artifact hashes stop publication. New builds invalidate the
record, and dry runs and failed tests never create it. Keep the
artifact directory intact until publication finishes. If the GitHub release is
already public, rerun its Actions workflow. Never replace a released version.
Issue a new version for code changes.

## Check an existing NuGet release

```sh
python Scripts/release.py v0.1.0-alpha.1 --verify-nuget
```

This read-only mode needs Python, the .NET SDK and gh with read access to the
repository. It runs from a fresh checkout without RimWorld or local artifacts.
It downloads the package and checksums from the matching GitHub release,
retries indexing failures every 60 seconds for up to 65 minutes, and compares
package contents excluding the gallery signature. Both consumer modes restore
into separate temporary caches from NuGet.org. Each restored package is checked
before building and inspecting the output DLLs. The command does not publish
or modify the checkout. Run it separately from all other release modes.
