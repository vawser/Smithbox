using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4::ScriptLuaBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::ScriptLuaBase", Vtable = 0x2766038)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct ScriptLuaBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Points to a DLLU::DLLua</summary>
    [FieldOffset(0xB8)]
    public nint DLLua;
}
