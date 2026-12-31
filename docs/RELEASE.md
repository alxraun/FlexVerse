# FlexVerse releases

- Run commands from the repository root.
- Set `VERSION` to the target SemVer without the `v` prefix.

## Preview locally

- Build and check release artifacts offline.

```bash
uv run Scripts/release.py "$VERSION" --dry-run
```

- Run distribution tests in RimWorld separately.

```bash
uv run Scripts/test.py --no-window -m distribution Tests/distribution
```

## Publish

- Start from a clean checkout matching `origin/main`.
- Run the release tests and publish to GitHub.

```bash
uv run Scripts/release.py "$VERSION"
```

- Confirm GitHub Actions published and verified the NuGet package.
- Publish the Workshop ZIP contents separately and verify installation through Steam.

## Draft and recovery

- To review the release before publication, add `--draft`.

```bash
uv run Scripts/release.py "$VERSION" --draft
```

- Keep `artifacts/v$VERSION/` intact.
- Resume from the same commit to publish the draft or retry an interrupted upload.

```bash
uv run Scripts/release.py "$VERSION" --resume
```

- If the GitHub release is already public, rerun the failed workflow.
- Use a new version for code changes.

## Verify a published package

- Check the NuGet package against the GitHub release and build both consumers.

```bash
python Scripts/release.py "$VERSION" --verify-nuget
```
