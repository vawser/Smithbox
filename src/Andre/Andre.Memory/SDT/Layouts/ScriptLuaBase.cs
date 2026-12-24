using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::ScriptLuaBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::ScriptLuaBase", Vtable = 0x296A1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct ScriptLuaBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Points to a DLLU::DLLuaDetail&lt;DLLU::DLLuaVersionTag50&gt;</summary>
    [FieldOffset(0xB8)]
    public nint DLLuaDetail_DLLuaVersionTag50;
}
