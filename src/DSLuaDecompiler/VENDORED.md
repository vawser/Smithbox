# DSLuaDecompiler (vendored)

Source: DSLuaDecompiler by katalash, MIT (see `LICENSE`). https://github.com/katalash/DSLuaDecompiler

Copied on 2026-11-19 from the local reference copy `F:\Programming\C#\# Reference\DSLuaDecompiler`. That copy isn't a git
checkout, so there is no commit hash: its newest source files are dated 2023-09-25.

`LuaDecompilerCore` is vendored, and since 2026-12-21 `LuaCompiler`, for the Lua Editor's Compile on Save option.
The upstream CLI (`DSLuaDecompiler`), `DecompilerTester`, the test projects and
the `SoulsFormats` submodule are left out. So is `LuaCompiler`'s HavokScript half (`Bindings/LuaHavokScript.cs`, `Compilers/LuaHavokScriptCompiler.cs`): upstream
ships no library for it.

`LuaCompiler/LuaNative/lua502.dll` is upstream's own build of Lua 5.0.2 (Windows x64; imports only KERNEL32; SHA-256
`e0fc26caba224e2fc1e4c02cddc86abcdc56c36cfd3249c8c3f96734d1fdfc39`). Lua is MIT: see `Licenses/Lua`.

## Local changes

| File | Change | Why |
|---|---|---|
| `LuaDecompilerCore/LuaDecompilerCore.csproj` | net7.0 → net10.0; `AllowUnsafeBlocks` set for every configuration; Smithbox's configuration list added | Upstream only allowed unsafe code in configurations named exactly `Debug`/`Release` |
| `LuaDecompilerCore/Passes/ExpressionPropagationPass.cs`, `LuaDecompilerCore/Utilities/JaggedArray.cs` | Removed upstream's leftover `Debugger.Break()` calls (on block 20, and on arrays over 1,000,000 elements) | They stop Smithbox whenever it runs under a debugger and a script hits them |
| `LuaDecompilerCore/Utilities/BinaryReaderEx.cs` | `ShiftJIS` is now `Encoding.GetEncoding("shift_jis")` (with `CodePagesEncodingProvider` registered); upstream used `Encoding.UTF8` | The Japanese strings in Lua 5.0 files decoded as U+FFFD. Distinct labels became equal strings, which also shifted constant indices on recompile (10 ER aicommon files) |
| `LuaDecompilerCore/FunctionPrinter.cs` (`VisitListRangeAssignment`) | A `SETLIST` left unfolded (other statements between the table's creation and it) prints as `t[1], t[2], … = a, b, …`; upstream printed `t[1...n] := a, b, …` | Upstream's form isn't Lua, so the text couldn't load: NR `c0000.hks` (`heroFootOffsetTables`) and DB_NT `c9997.hks` (`g_TransController`). Same effect: SETLIST stores already-evaluated values, and a multiple assignment evaluates all values first |
| `LuaCompiler/LuaCompiler.csproj` | net7.0 → net10.0; Smithbox's configuration list; `lua502.dll` copied beside the assemblies, not into `LuaNative/`, and left out of the Linux and macOS configurations | The release layout moves top-level libraries into `Libs` with the assemblies; a subfolder would be left behind |
| `LuaCompiler/Bindings/Lua50.cs`, `Compilers/Lua50Compiler.cs`, `ICompiler.cs` | Library name `lua502`; a `chunkName` argument; the stream's `GCHandle` is freed; a failed `lua_open` throws | Upstream passed the source itself as the chunk name, without a terminating null, and leaked a handle on every compile |
