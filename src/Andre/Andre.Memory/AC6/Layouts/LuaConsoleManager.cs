using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>LuaConsoleManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("LuaConsoleManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct LuaConsoleManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xB8)]
    public DLLuaDetail_DLLuaVersionTag50* DLLuaDetail_DLLuaVersionTag50;
}
