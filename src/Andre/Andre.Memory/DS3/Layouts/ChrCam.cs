using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::ChrCam</summary>
[GameClass("NS_SPRJ::ChrCam", Vtable = 0x279D400, Size = 0x10E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10E0)]
public unsafe struct ChrCam
{
    [FieldOffset(0x0)]
    public SprjPersCam Base;

    /// <summary>Points to a NS_SPRJ::ChrExFollowCam</summary>
    [FieldOffset(0x60)]
    public nint ChrExFollowCam;

    /// <summary>Points to a NS_SPRJ::ChrAimCam</summary>
    [FieldOffset(0x68)]
    public nint ChrAimCam;

    /// <summary>Points to a NS_SPRJ::FallDieCam</summary>
    [FieldOffset(0x70)]
    public nint FallDieCam;

    /// <summary>Points to a NS_SPRJ::BallistaAimCam</summary>
    [FieldOffset(0x78)]
    public nint BallistaAimCam;

    [FieldOffset(0x10D8)]
    public ulong Unk_10D8;
}
