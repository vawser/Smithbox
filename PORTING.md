# Porting Smithbox to Linux or macOS

Smithbox is released for Windows only. This guide is for people who want to maintain a Linux or macOS fork. The main
project keeps that work small: everything that depends on Windows sits behind a few clearly named places, and every
build compiles all the code, so a fork can follow `main` without carrying large patches.

Nobody in the main project tests Linux or macOS. Expect to find problems the first time you run it.

## What already works

- **Building.** `Release-linux` and `Release-osx` compile. GitHub Actions checks this on every push (the
  "Compile (Linux)" and "Compile (macOS)" jobs), so you'll know when a change on `main` breaks it.
- **Libraries from NuGet.** ImGui (with ImPlot, ImNodes, ImGuizmo), SDL2, DirectXTex, the file dialog, the Vulkan memory
  allocator and zstd come with native files for Linux and macOS, so a build includes them automatically.
- **Finding games in Steam.** `SteamGameLocator` checks the usual Steam folders on Linux (`~/.steam/steam`,
  `~/.local/share/Steam`) and macOS.
- **Opening folders and links.** Uses `xdg-open` on Linux and `open` on macOS.
- **Reading game archives.** BHD header decryption uses a managed fallback when the native Windows decryptor isn't
  available.
- **Texture encoding.** Uses the CPU when Direct3D 11 isn't available.

## What a port has to supply

### 1. Native libraries with no NuGet package
Put them in `src/Smithbox.Data/Native/linux-x64/` or `src/Smithbox.Data/Native/osx/`. A Linux or macOS build copies
that folder's contents next to the program. [Native/README.md](src/Smithbox.Data/Native/README.md) lists each library,
the name the code asks for, and where its source is:

- **NavGen** (navmesh generation): C++ source in `src/native/NavGen`. Today it only has a Visual Studio project.
- **veldrid-spirv** (shader compilation for the 3D view).
- **vgmstream-cli** (Sound Editor playback).

### 2. Oodle
Elden Ring, Nightreign, Sekiro and Armored Core VI compress their files with Oodle. Smithbox doesn't ship it: on Windows
it copies `oo2core_*_win64.dll` from the game folder. The games are Windows builds, so a Linux or macOS game folder (for
example under Proton) only has the Windows DLL, which can't be loaded natively.

A port needs a native Oodle library under the name Smithbox looks for: `liboo2corelinux64.so.6` / `.8` / `.9`, or
`liboo2coremac64.2.6.dylib` / `.2.8` / `.2.9`, placed next to the program. These names are set in one place:
`Oodle.LibraryFileName` in `src/Andre/SoulsFormats/SoulsFormats/Util/Oodle.cs`. A resolver in the same file maps the
code's `oo2core_6/8/9` imports to them. Smithbox logs a message when it finds only the Windows DLL.

Older games (Dark Souls 1–3, Bloodborne, Demon's Souls) don't use Oodle.

### 3. Your platform class
`src/Smithbox.Program/Platforms/` holds everything that depends on the operating system:

| File | What it does |
|---|---|
| `IPlatform.cs` | The interface: open folder, reveal file, open link, Oodle file names, sound decoder name, and which optional features work |
| `PlatformServices.cs` | Picks the implementation at startup; `FindGameProcesses` is the single place tools look for a running game |
| `WindowsPlatform.cs` | Windows (the supported platform) |
| `UnixPlatform.cs` | The Linux/macOS starting point; override what you need |

## Features that stay Windows-only (for now)

These report as unavailable through `IPlatform.Features` instead of failing:

- **Game memory** (`Features.GameMemory`): the param, character, text and material reloaders, Game Link, item/SpEffect
  gib and the Scaleform reloader. They read and write a running game with Windows process APIs (`Memory/Kernel32.cs`
  and the reloader files). Every one finds its game through `PlatformServices.FindGameProcesses`, which returns nothing
  where this feature is off, so the tools behave as if the game isn't running. A port that can reach games under
  Proton/Wine would start there.
- **GPU texture encoding** (`Features.GpuTextureEncoding`): Direct3D 11. The CPU encoder is used instead.
- **Native BHD decryption** (`Features.NativeBhdDecrypt`): the Rust library. The managed decryptor is used instead.

## Building and packaging

```
dotnet build src/Smithbox.Vulkan/Smithbox.Vulkan.csproj -c Release-linux
dotnet build Smithbox.Release/Smithbox.Release.csproj -c Release-osx -p:RuntimeIdentifier=osx-arm64
```

`Smithbox.Release` collects the apps into `Smithbox.Release/Output`. On Windows it also moves libraries into a `Libs`
folder. On Linux and macOS it keeps a flat layout, because those systems have no equivalent of the Windows call that
lets native libraries load from a subfolder (`Application/LibraryFolder.cs`).

The Vulkan app needs a Vulkan driver (on macOS, MoltenVK). The OpenGL app is the simpler place to start.

## Keeping a fork easy to maintain

- Use runtime checks (`OperatingSystem.IsWindows()`) rather than `#if WINDOWS`, so every build compiles every branch.
- Put new OS-specific behaviour in your `IPlatform` class, not at call sites.
- If something you fix helps every port (a path separator, a missing check), consider sending it upstream.
