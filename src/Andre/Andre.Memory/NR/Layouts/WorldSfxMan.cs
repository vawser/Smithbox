using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldSfxManImp</summary>
[GameClass("CS::WorldSfxManImp", Vtable = 0x2C81DE8, Size = 0x47A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x47A0)]
public unsafe struct WorldSfxMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public int Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x4690)] public ulong Unk_4690;
    [FieldOffset(0x4780)] public int Unk_4780;
}
