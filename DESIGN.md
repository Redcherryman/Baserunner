# Baserunner — Design (awaiting Aiden approval to build)

Name locked by Aiden, Dec 5 2026: **Baserunner**

## What it is
Our own UWP shell/launcher for Xbox One S (and Series X|S) in Developer Mode,
to give Aiden full PC-like use of the console. Launched from Dev Home like any
other sideloaded UWP package. Not a native OS, not a jailbreak — runs inside
the UWP sandbox.

## Who builds it
Aiden cannot build UWP himself (no Windows build machine — MacBook dead,
Nextbook inadequate). Muse writes all code on the Linux VM; build/packaging
must happen on a Windows machine (proposed: GitHub Actions `windows-latest`
runner, MSBuild, SideloadOnly). Muse delivers a signed package artifact;
Aiden installs the `.cer` once, then the package via Xbox Device Portal from
his tablet/phone browser on the same network. Nothing goes to GitHub without
Aiden's explicit approval (every GitHub write triggers his approval card;
always name exactly WHAT is being pushed).

## Proposed stack (Muse suggestion, not yet approved)
- C# + XAML UWP, x64, TargetDeviceFamily Windows.Xbox (+ Windows.Universal)
- MinVersion 10.0.17763.0, MaxVersionTested 10.0.22621.0 (matches existing
  Pixie manifest at pixie-engine/xbox/Package.appxmanifest)
- Identity: Name `Baserunner` (placeholder until Store ID reserved, if ever),
  Publisher `CN=Aiden` — signing cert subject must match Publisher exactly
- Capabilities v0.1: internetClient, removableStorage (USB via pickers)
- Pixie C++ D3D11 CoreWindow shell (pixie-engine/src/platform/uwp/) kept for
  later 3D/canvas use; not the v1 UI stack

## Package type
Ship neutral; set App vs Game in Dev Home (tile > View details > App type).
Designation can reset on reinstall. Muse suggestion: default shell to App
(1GB, paused not killed when launching other apps), flip to Game (5GB,
full GPU) in Dev Home to test the larger budget. Aiden's call.

## Input (decisive unknown — probe first)
- Controller-first: left stick = cursor, A = click/confirm, B = back,
  LB/RB = switch windows, DPad = arrows (same mapping as Pixie UWP shell)
- USB keyboard: CoreWindow KeyDown / XAML text input for typing
- Physical USB mouse: best-effort only. Microsoft Q&A says hardware mouse
  is not broadly available to UWP developers on Xbox; DesktopMode notes
  Mouse APIs need Microsoft's CN on the cert. Pixie BUILD_AND_DEPLOY.md
  claims CoreWindow mouse works — unverified on Aiden's One S. The v0.1
  probe on real hardware is the verdict; do not design v1 around mouse
  until the probe proves it.

## v0.1 Probe (proposed first build — ONE decisive test)
Fullscreen OLED black (#000000) + hot pink (#FF4D94) + white text.
Shows: controller cursor, input event log, memory readout (App vs Game),
WebView2 test page load, file picker opening a .txt from USB/LocalState.
Pass = input paths + WebView2 + file access proven on Aiden's One S.
No window manager, no editor, no media player in v0.1.

## v0.2 Desktop slice (only if probe passes, scope to be approved)
Start menu + taskbar + fake window manager, Files, Notepad/code editor,
WebView2 browser/web apps, media player, system monitor, settings/theme.
Deferred: native SSH client (use web SSH in browser), URI app launcher,
any Win32/.exe loader.

## Hard limits (baked in)
UWP x64 only; 2GB max per file in dev mode; sandboxed LocalState + picker-
granted USB only; no drivers; no compiler/shell on-box; other UWP apps
launchable only via URI protocol; retail games/apps do not run in dev mode.

## Status
- Dec 5 2026: Name locked (Baserunner). Design proposed.
- Dec 5 2026: Aiden green-lit the private GitHub repo. v0.1 probe scaffolded
  locally (C# XAML UWP, CI workflow generates PNG assets + self-signed
  CN=Aiden cert on windows-2022, builds SideloadOnly x64 bundle).
  App vs Game default: ship neutral, set in Dev Home (Muse suggestion App
  first, flip to Game to test 5GB). On-device probe verdict still pending.
