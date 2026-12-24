using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>SprjLuaEventMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SprjLuaEventMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjLuaEventMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public SprjLuaEventProxy* LuaEventProxy;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
