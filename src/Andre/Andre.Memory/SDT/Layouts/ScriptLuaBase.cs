using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::ScriptLuaBase</summary>
[GameClass("FD4::ScriptLuaBase", Vtable = 0x296A1C0, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct ScriptLuaBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xB8)]
    public DLLuaDetail_DLLuaVersionTag50* DLLuaDetail_DLLuaVersionTag50;
}
