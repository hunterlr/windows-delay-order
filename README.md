# Scheduled order client

> WinForms client that queues a timed order and reports the server result live over WebSocket.

## What it does

A flash sale has a start time, and the order has to leave at that moment — not a second earlier,
not three seconds later. This client holds the parameters locally, waits for the moment, and
submits against a job server; the server pushes state back over WebSocket so the operator sees
the outcome without refreshing anything.

| Field | Meaning |
|---|---|
| `comtimetb` | the moment to submit (time of day) |
| `valuetb` | quantity |
| `buymemtb` | account / member identifier to submit under |
| `newpricetLB1` | price to submit at |
| `resulttb` | server response, appended live |
| `checkBox1/2`, radio buttons | per-run switches (retry, dry-run style behaviour) |

`shbtn` starts the run, `clearbtn` clears the log.

## Flow

1. log in — the client opens a WebSocket and authenticates against the REST endpoint
2. fill in time, quantity, price
3. press start; the client waits, submits at the target moment, and streams the result into the
   log pane
4. the connection stays open so state changes arrive without polling

## Notes

- The server address is one field in `Global.cs`; it ships as `127.0.0.1`.
- No account, password or token is stored in the repository.

## Tech

WinForms on .NET Framework 4.x, built with MSBuild only — no installer, no NuGet restore.
Third-party assemblies are vendored under `lib/` so the project compiles on a machine with no
package feed:

| Assembly | Licence |
|---|---|
| Newtonsoft.Json | MIT |
| websocket-sharp | MIT |
| Interop.MSHTML | ships with the .NET Framework |

## Build

```bat
%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe WindowsDelayOrder.csproj /p:Configuration=Release
```

Output goes to `bin\Release\`. There is no installer: copy the folder and run the exe.

## Configuration

The server address is a single field in `Global.cs` and ships pointing at `127.0.0.1`. Replace it
with your own endpoint before using the client. No credentials, tokens or keys are stored in this
repository — the client authenticates at runtime and keeps nothing on disk.
