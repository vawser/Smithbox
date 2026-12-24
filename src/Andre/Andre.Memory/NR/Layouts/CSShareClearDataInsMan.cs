using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSShareClearDataInsManImp</summary>
[GameClass("CS::CSShareClearDataInsManImp", Vtable = 0x2C82450, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSShareClearDataInsMan
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSShareClearDataInsMan Base;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;
}
