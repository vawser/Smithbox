using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventObjActExecInfo</summary>
[GameClass("CS::CSEventObjActExecInfo", Vtable = 0x2A795F0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventObjActExecInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
