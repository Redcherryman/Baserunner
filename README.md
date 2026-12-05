# Baserunner

Our own UWP shell for Xbox One S / Series X|S in Developer Mode — PC-like use
of the console, launched from Dev Home. Private project by Aiden J.S. Scoggins.

## v0.1 Probe
One decisive test on real hardware: controller cursor, USB keyboard typing,
physical USB mouse (yes/no), WebView2 page load, file picker (USB/LocalState),
memory readout in App vs Game mode. OLED black + hot pink (#FF4D94).

## Build
Built by GitHub Actions (`windows-latest`, MSBuild, SideloadOnly) — Aiden does
not build locally. Every build generates a fresh self-signed dev certificate
(`CN=Aiden`), so install the `.cer` from the artifact once per build, then
install the `.appxbundle` via Xbox Device Portal.

See DESIGN.md for the full plan and hard limits.
