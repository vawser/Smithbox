using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFlverDrawSystem</summary>
[GameClass("CS::CSFlverDrawSystem", Vtable = 0x2B738F0, Size = 0x1140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1140)]
public unsafe struct CSFlverDrawSystem
{
    [FieldOffset(0x0)]
    public GXFlverDrawSystem Base;

    [FieldOffset(0x1110)]
    public ulong Unk_1110;

    [FieldOffset(0x1118)]
    public ulong Unk_1118;

    [FieldOffset(0x1120)]
    public ulong Unk_1120;

    [FieldOffset(0x1128)]
    public ulong Unk_1128;

    [FieldOffset(0x1130)]
    public ulong Unk_1130;
}
