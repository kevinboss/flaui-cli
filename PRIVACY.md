# Privacy policy

`flaui-cli` runs locally on your Windows machine and sends no data over the network.

## Data accessed and processed

When you run commands, `flaui-cli` reads only the inputs and UI data needed to carry out those commands:

- UI Automation and WPF trees: `launch`, `attach`, `snapshot`, `windows`, `wait`, `get`, and action commands read window titles, control types, bounds, element names, IDs, class names, help text, values, and states from the target application (`desktop` and `attach --title` inspect all top-level windows on the desktop).
With `launch --inproc`, the embedded agent reads the WPF visual tree and control properties inside the launched process and uses automation peers for actions.
- Screenshots and OCR: `screenshot` captures the active window, a referenced element, or the full screen when no window is active.
`ocr` captures the active window or a referenced element as pixels and passes that image to Windows' built-in local `Windows.Media.Ocr` API to extract text and screen coordinates.
- Batch input: `batch` reads a JSON command array from standard input or from the file you pass to `--file`.

## Saved captures and local state

`flaui-cli` writes files or keeps state only on your own machine:

- Session daemon and agent pipes (in memory only): Each session starts a detached background process listening on a local Windows named pipe (`\\.\pipe\...`) that holds the target app handle, UI Automation state, active window reference, and element map in memory.
With `launch --inproc`, the launched WPF app also hosts a local named pipe and element map in memory.
- Screenshots: `screenshot` writes a PNG to `%LOCALAPPDATA%\flaui-cli\shots\shot-<timestamp>.png`, or to the path you pass with `--filename`.
- In-process agent: `launch --inproc` extracts `flaui-cli.Agent.dll` to `%LOCALAPPDATA%\flaui-cli\agent\<hash>\flaui-cli.Agent.dll` so .NET can load it as a startup hook.
- Claude Code skill: `skill install` copies the bundled `SKILL.md` to `%USERPROFILE%\.claude\skills\flaui-cli\SKILL.md`.

## Retention and deletion

- Daemon state clears when the daemon exits, either after 10 minutes idle or when you run `close`, `close-all`, or `kill-all`.
Any in-process agent state inside a launched app clears when that app exits.
- Saved files remain on disk until you delete them.
Remove `%LOCALAPPDATA%\flaui-cli` to clear default screenshots and extracted agent binaries.
Delete any custom `--filename` outputs yourself, and remove `%USERPROFILE%\.claude\skills\flaui-cli\SKILL.md` if you installed the skill.

## Network, telemetry, and sharing

`flaui-cli` makes no network connections, collects no telemetry or analytics, and transmits or shares no captured data with the author or third parties.
