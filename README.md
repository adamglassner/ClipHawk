<p align="center"><img src="assets/cliphawk-256.png" width="128" alt="ClipHawk icon"></p>

# ClipHawk

A free video editor for Windows from **Bytehawk Studio**, part of the Hawk suite. It's meant to do the job of Adobe Premiere Pro, DaVinci Resolve, Final Cut Pro and CapCut: a media bin, Source and Program monitors, a multitrack timeline with cuts, trims and transitions, effects and keyframes, color grading, audio mixing, titles and auto captions, and export for YouTube and social media. It uses Bytehawk's Hawkline look (the same left sidebar as GuardHawk, LedgerHawk, PixelHawk and the other Hawk apps).

> **Preview (0.1.0): this is the shell.** Four sample projects open in a Premiere-style Editor: you can look through their media bins, sequences, clips, markers and playheads, and pick tools from the toolbox. Importing your own media, playback, editing, effects and export are marked **coming soon**.

## What's in the shell

- **Hawkline sidebar:** New project, search, Home, Editor, Projects, Media & import, Timeline editing, Effects & transitions, Color, Audio, Titles & captions, Smart tools, Export, recent projects, light/dark mode and Settings.
- **Editor:** project tabs, a media bin with thumbnails, durations and formats, a Program monitor with a preview frame, timecode and transport controls, an inspector with the sequence's settings, an 11-tool toolbox with Premiere's shortcuts (V, A, B, N, R, C, Y, P, H, Z, T), and a timeline with video and audio tracks, colored clips, audio waveforms, markers and the playhead.
- **Projects:** every sample project with preview frames and filters (starred, shared, YouTube, Short, Ad, Wedding), plus presets for new sequences (YouTube 1080p and 4K, vertical 9:16 for Shorts, TikTok and Reels, square, cinema 4K and more).
- **Home:** recent projects, sequence presets, what's in this preview and what's coming.
- A "coming soon" page for every planned section, listing what it will do.
- Light and dark mode.

## Sample projects

| Project | Format | Length |
|---|---|---|
| Coastal Road Trip (YouTube vlog) | 1920 × 1080 · 30 fps | 2:16 |
| Harbor Lights Café ad | 1920 × 1080 · 30 fps | 0:30 |
| 5 AM morning routine (vertical short) | 1080 × 1920 · 30 fps | 0:18 |
| Maya & Theo wedding highlight | 1920 × 1080 · 24 fps | 4:00 |

The people, places and businesses are made up.

## Planned

- Import video, audio and images; bins, metadata and proxies for 4K–8K footage; Source monitor with In and Out points
- Real-time playback with J/K/L shuttle
- Timeline editing: razor, ripple, roll, slip and slide; snapping; linked clips; multicam; nested sequences; magnetic mode; undo
- Transitions, effects, keyframes, speed ramps, stabilization, chroma key, masks
- Color: wheels, curves, HSL, LUTs, scopes, shot matching, HDR
- Audio: mixer, ducking, noise reduction, loudness, voiceover recording, send to WaveHawk
- Titles, lower thirds and auto captions (SRT/VTT)
- Smart tools: auto reframe to vertical, scene detection, silence removal, beat sync, background removal
- Export with presets for YouTube, TikTok and Instagram; H.264, H.265, AV1, ProRes and DNxHR up to 8K
- Open and exchange projects with Premiere Pro, Final Cut Pro (FCPXML), DaVinci Resolve and CapCut

## Run it

- **Installer:** `ClipHawk-<version>-Setup.exe` from Releases (or through the Bytehawk Studio Launcher).
- **From source:** install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), then double-click `run.bat`.
- **Build the exe, zip and installer:** `.\build.ps1` (needs Inno Setup 6: `winget install JRSoftware.InnoSetup`).

## Project layout

| Path | What |
|---|---|
| `src/ClipHawk.Desktop` | WPF (.NET 8) app |
| `src/ClipHawk.Desktop/Models` | Sample projects, sidebar sections, tools, icon names |
| `src/ClipHawk.Desktop/Views` | Home, Editor, Projects and "coming soon" pages |
| `src/ClipHawk.Desktop/Services` | Settings, theme, self-test and screenshots (used by CI) |
| `installer/ClipHawk.iss` | Inno Setup installer |
| `tools/` | Icon, icon-font and installer-image generators |

## Releasing

Change `<Version>` in `src/ClipHawk.Desktop/ClipHawk.Desktop.csproj` and push to `main`. GitHub Actions builds the app, runs the self-test and the installer test, takes screenshots, and publishes GitHub Release `v<version>` with the Setup .exe and a portable zip. The Bytehawk Studio Launcher installs and updates ClipHawk from that release.

© 2026 Bytehawk Studio
