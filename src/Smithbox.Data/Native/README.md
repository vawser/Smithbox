# Native libraries for Linux and macOS ports

Smithbox ships Windows only. These folders are where a Linux or macOS port puts the native libraries that have no
NuGet package. A `Release-linux` build copies everything in `linux-x64/` to the top of the program folder; a
`Release-osx` build copies everything in `osx/`. Subfolders are kept, so `linux-x64/vgmstream/vgmstream-cli` ends up in
`vgmstream/`.

| Library | Imported as | What it's for | Source |
|---|---|---|---|
| NavGen | `NavGen.dll` | Navmesh generation (Map Editor) | `src/native/NavGen` (C++; Windows project only today) |
| veldrid-spirv | `libveldrid-spirv` → `libveldrid-spirv.so` / `.dylib` | Shader compilation for the 3D view | [veldrid-spirv](https://github.com/veldrid/veldrid-spirv) |
| vgmstream | `vgmstream/vgmstream-cli` (a program, not a library) | Sound Editor decoding | [vgmstream](https://github.com/vgmstream/vgmstream) (ISC) |
| bhd5 decrypt (optional) | `bhd5_decrypt_rust.dll` | Faster archive header decryption; only used on Windows, a managed fallback runs elsewhere | `src/Andre/Andre.Formats/native/bhd5-decrypt-rust` (`cargo build --release`) |

NavGen is imported with a `.dll` file name (`DllImport("NavGen.dll")` in the Map Editor's navigation code). The
simplest port either ships its library under exactly that name, or changes the import name to `NavGen` so .NET looks for
the usual `libNavGen.so` / `libNavGen.dylib`.

Libraries that come from NuGet packages for every platform don't belong here: ImGui (cimgui, cimplot, cimnodes,
cimguizmo), SDL2, DirectXTex, the file dialog (nfd), the Vulkan memory allocator and zstd.

Oodle is never shipped. Smithbox copies it from the game folder at runtime, but the games are Windows builds, so on
Linux/macOS it has to come from somewhere else. See PORTING.md.

`osx/` holds universal (arm64 + x86_64) libraries, or libraries for the one architecture the port builds.
