using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::LockTgtManImp</summary>
[GameClass("NS_SPRJ::LockTgtManImp", Vtable = 0x284AAB0, Size = 0x2980)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2980)]
public unsafe struct LockTgtMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x2820)]
    public ushort Unk_2820;

    [FieldOffset(0x2828)]
    public ChrCam* ChrCam;

    [FieldOffset(0x2960)]
    public ulong Unk_2960;
}
