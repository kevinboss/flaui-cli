# Contributing

`flaui-cli` is Windows-only. The main CLI and core library target
`net10.0-windows10.0.19041.0` for FlaUI (UIA3) and Windows OCR, while the
embedded in-process WPF agent targets `net8.0-windows`.

## Prerequisites

- Windows
- [Git](https://git-scm.com/downloads)
- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), the version `global.json` pins

## Building and testing

```bash
dotnet build flaui-cli.slnx
dotnet test --project tests/flaui-cli.Tests
dotnet run --project src/flaui-cli -- <command>
dotnet publish src/flaui-cli/flaui-cli.csproj -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o publish
```

Windows only. The publish step produces a single `publish/flaui-cli.exe`; put it
on your `PATH`.

`flaui-cli` ships as a self-contained single-file executable rather than a .NET
global tool because FlaUI requires a `-windows` target framework, which .NET
global tools reject.

The tests in `tests/flaui-cli.Tests` cover the logic that runs without a live UI: the daemon and agent wire protocols, key names, ref routing, and the snapshot and OCR text helpers.

## Manual verification

Verify changes to UI Automation, the in-process agent's WPF tree, OCR or the CLI commands by hand, since the automated tests drive no real window.
Try your changes against a Windows desktop app such as `notepad.exe`, or build and launch the sample WPF application:

```bash
dotnet build samples/DemoWpfApp/DemoWpfApp.csproj
```

## Repository layout

- `src/flaui-cli/`: CLI entry point, command definitions, named-pipe daemon
  host and client, and output renderer.
- `src/flaui-cli.Core/`: UI Automation session management via FlaUI (UIA3),
  snapshot builder, element registry, OCR, window capture, and in-process agent
  client and deployer.
- `src/flaui-cli.Agent/`: Embedded .NET 8 WPF startup hook agent served over a
  named pipe.
- `tests/flaui-cli.Tests/`: xUnit tests for the logic that needs no live UI.
- `samples/DemoWpfApp/`: Sample WPF application for manual testing.
- `skill/SKILL.md`: Claude Code skill embedded as a resource in `flaui-cli.exe`
  for `flaui-cli skill install`.

## Releases

Publishing a GitHub release runs `.github/workflows/publish.yaml`.
It runs the checks of `ci.yml` first.
Then it builds a self-contained single-file `win-x64` binary, stamped with the version from the release tag.
It attaches `flaui-cli-<tag>-win-x64.zip`, `flaui-cli.exe` and a `SHA256SUMS` file to the release.
Once the build is attached, `winget.yml` submits it to winget.
The Scoop manifest in the maple bucket picks up the new release by itself.

## Pull requests

Keep each pull request to one topic.
Before you open it, run the tests and verify what they do not cover as described in [Manual verification](#manual-verification).
Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/).
Enable the pre-commit hook once per clone with `git config core.hooksPath .githooks`: it formats the staged C# with CSharpier.
