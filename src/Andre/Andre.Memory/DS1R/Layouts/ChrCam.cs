using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::ChrCam</summary>
[GameClass("NS_FRPG::ChrCam", Vtable = 0x12EEBE8, Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct ChrCam
{
    [FieldOffset(0x0)]
    public FrpgPersCam Base;

    /// <summary>Points to a NS_FRPG::ChrExFollowCam</summary>
    [FieldOffset(0x60)]
    public nint ChrExFollowCam;

    /// <summary>Points to a NS_FRPG::ChrAimCam</summary>
    [FieldOffset(0x68)]
    public nint ChrAimCam;

    /// <summary>Points to a NS_FRPG::FallDieCam</summary>
    [FieldOffset(0x70)]
    public nint FallDieCam;

    /// <summary>Points to a NS_FRPG::BallistaAimCam</summary>
    [FieldOffset(0x78)]
    public nint BallistaAimCam;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;
}
