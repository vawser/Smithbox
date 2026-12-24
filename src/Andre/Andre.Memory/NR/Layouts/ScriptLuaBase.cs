using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::ScriptLuaBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::ScriptLuaBase", Vtable = 0x2C06A00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct ScriptLuaBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xB8)]
    public DLLuaDetail_DLLuaVersionTag50* DLLuaDetail_DLLuaVersionTag50;
}
