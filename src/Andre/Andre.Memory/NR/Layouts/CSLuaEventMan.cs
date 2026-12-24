using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSLuaEventManImp. Its size isn't known: the struct ends at the last field found. Runs the Lua event scripts.</summary>
[GameClass("CS::CSLuaEventManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSLuaEventMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    [Source("constructor makes it")]
    public CSLuaEventProxy* EventProxy;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
