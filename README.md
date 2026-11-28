# Smithbox
Smithbox is a modding tool for Elden Ring, Elden Ring: Nightreign, Armored Core VI, Sekiro, Dark Souls 3, Dark Souls 2, Dark Souls 1, Bloodborne, and Demon's Souls.

[![GitHub release](https://img.shields.io/github/release/vawser/Smithbox.svg)](https://github.com/vawser/Smithbox/releases/latest)
[![Github All Releases](https://img.shields.io/github/downloads/vawser/Smithbox/total.svg)](https://github.com/vawser/Smithbox/releases/latest)
[![Smithbox Discord](https://img.shields.io/badge/Discord%20-%237289DA.svg?&logo=discord&logoColor=white)](https://discord.gg/5p9bRKkK4J)

## Features
Smithbox reads the game's files directly, so you don't need to unpack the game first. Some editors only work with some games.

**The world**
- **Map Editor**: move, add and remove enemies, objects, items and lights in a 3D view of the map.
- **EMEVD Editor**: the event scripts that control what happens in the world, such as boss fights, doors and item pickups.
- **Cutscene Editor**: view and adjust cutscenes.
- **Graphics Param Editor**: lighting, fog and colour settings for each area.

**Game data**
- **Param Editor**: the tables behind most of the game, such as weapon stats, enemy health, item effects and drop rates.
- **Text Editor**: in-game text, such as item names, descriptions and dialogue.
- **ESD Editor**: how NPCs talk, and how shops and menus behave.
- **Lua Editor**: the scripts that decide how enemies fight.
- **Projectile Editor**: projectiles such as arrows and spells.

**Characters and animation**
- **Model Editor**: view and edit 3D models of characters, weapons and objects.
- **Animation Editor**: adjust existing animations.
- **Time Act Editor**: what happens during an animation, such as when an attack hits or a sound plays. Includes playback.
- **Behavior Editor**: how characters move from one animation to the next.
- **Havok Editor**: the animation and physics files the games use.
- **FaceGen Editor**: character faces.

**Looks and sound**
- **Material Editor**: how surfaces look, such as metal, cloth or skin.
- **Texture Editor**: view and export the game's images, or edit GFX files.
- **FX Editor**: visual effects such as fire, magic and sparks.
- **Sound Editor**: listen to and export the game's sounds.

**Files**
- **File Browser**: browse the game's files and your project's files, and export them.

## Usage
Start **Smithbox.Vulkan.exe** for the full version of Smithbox.

If Smithbox closes straight away or your graphics card is old, start **Smithbox.OpenGL.exe** instead. It has the same editors, but without the 3D view, which mostly affects the Map Editor and Model Editor.

## Requirements
* Windows 10 or 11, 64-bit. You don't need to install .NET: it comes with Smithbox.
* [Visual C++ Redistributable x64](https://aka.ms/vs/17/release/vc_redist.x64.exe)
* For the 3D view: a graphics card that supports Vulkan 1.3, with up-to-date drivers. That means NVIDIA 900 series or newer, or AMD Radeon 400 series or newer.
* Intel graphics don't work well at the moment. You'll need an NVIDIA or AMD card for the 3D view.
* 4 GB of video memory (8 GB recommended) to edit maps in Dark Souls 3, Bloodborne, Sekiro or Elden Ring, as their maps are large.

Smithbox is released for Windows only. If you'd like to maintain a Linux or macOS version, see [PORTING.md](PORTING.md).

## Links
Smithbox is a fork of [DSMapStudio](https://github.com/soulsmods/DSMapStudio).

### Guides
You can find guides for Smithbox at [soulsmodding.com](https://www.soulsmodding.com/doku.php?id=smithbox).

### Other tools
* **Unpacking the game**: Smithbox doesn't need it, but if you want the files on disk, use [Nuxe](https://github.com/JKAnderson/Nuxe/releases).
* **Event scripts**: [DarkScript3](https://github.com/AinTunez/DarkScript3), an alternative to the EMEVD Editor.
* **NPC and menu scripts**: [ESDLang](https://github.com/thefifthmatt/ESDLang) or [ESDStudio](https://github.com/GompDS/ESDStudio), alternatives to the ESD Editor.

## Troubleshooting
### The game says my save is corrupted when I launch my mod
This comes from how the mod is launched, not from Smithbox. For most recent games, use [ME3](https://github.com/garyttierney/me3) to launch mods. Smithbox can create an ME3 profile for you.

For Dark Souls 1, Dark Souls 2 and Dark Souls 3 before version 1.15.2, use ModEngine2 or a similar launcher. Create your character with the unmodded game first, then turn your mods on.

### Smithbox starts and then closes straight away
Your graphics card probably doesn't support Vulkan. Start **Smithbox.OpenGL.exe** instead. Everything works except the 3D view.

### Smithbox shows an error message
Please report it on the [Smithbox Discord](https://discord.gg/5p9bRKkK4J) or in the [Issues](https://github.com/vawser/Smithbox/issues) tab, with the error message. Smithbox also saves a crash log, and the message tells you where.

### How do I get the latest development build?
Official releases come out when a large set of changes is finished. To try newer changes sooner:

1. Open the [Actions](https://github.com/vawser/Smithbox/actions) tab and pick the latest successful run on `main`.
2. At the bottom of the run's page, download the file named **Smithbox-SHA...**.

You need a GitHub account to download it. Development builds may have unfinished features.

## License
Smithbox is licensed under the [GNU General Public License v3.0 or later](LICENSE).

Smithbox is a fork of DSMapStudio, whose code (Copyright (c) 2018 Katalash, Meowmaritus) is used under the MIT License. Third-party components and their licenses are listed in [Licenses](src/Smithbox.Data/Licenses), which is also included in each release.

Smithbox doesn't include Oodle, a compression library some games use. Smithbox copies it from your game folder when needed.

## Support
If you enjoy Smithbox, feel free to support me (Vawser) via [Ko-fi](https://ko-fi.com/vawser)!

## Credits (Smithbox)
* Vawser
* ivi
* nex3
* gixxpunk
* Strackeror
* FireWolf700
* GoogleBen
* LordExelot
* Pear0533
* Metito
* WarpZehpyr
* twistedgwazi
* FeeeeK
* colaaaaaa123
* alson041
* gracenotes

## Credits (DSMapStudio)
* Katalash
* philiquaz
* george
* thefifthmatt
* TKGP
* Nordgaren
* [Pav](https://github.com/JohrnaJohrna)
* [Meowmaritus](https://github.com/meowmaritus)
* [PredatorCZ](https://github.com/PredatorCZ)
* [Horkrux](https://github.com/horkrux)
* Shadowth117

## Libraries
Smithbox uses the following libraries and projects:
* [SoulsFormats](https://github.com/JKAnderson/SoulsFormats) - Credit to TKGP
* [SoapstoneLib](https://github.com/soulsmods/SoapstoneLib) - Credit to gracenotes
* [HKLib](https://github.com/The12thAvenger/HKLib) - Credit to The12thAvenger
* [Hexa.NET.ImGui](https://github.com/HexaEngine/Hexa.NET.ImGui) - Credit to JunaMeinhold
* [Tracy Profiler](https://github.com/wolfpld/tracy)
* [Veldrid](https://github.com/veldrid/veldrid)

## AI Disclaimer
Claude Code with Opus 5.5 has been used to generate code and metadata within Smithbox.
