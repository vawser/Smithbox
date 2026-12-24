using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::LockTgtManImp</summary>
[GameClass("NS_FRPG::LockTgtManImp", Vtable = 0x133FAA8, Size = 0x1580)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1580)]
public unsafe struct LockTgtMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x1430)] public byte Unk_1430;
    [FieldOffset(0x1438)] public ChrCam* ChrCam;
    [FieldOffset(0x1560)] public ulong Unk_1560;
}
