using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrCam</summary>
[GameClass("CS::ChrCam", Vtable = 0x2A2CA18, Size = 0x1130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1130)]
public unsafe struct ChrCam
{
    [FieldOffset(0x0)] public CSPersCam Base;

    /// <summary>Points to a CS::ChrExFollowCam</summary>
    [FieldOffset(0x60)] public nint ChrExFollowCam;

    /// <summary>Points to a CS::ChrAimCam</summary>
    [FieldOffset(0x68)] public nint ChrAimCam;

    /// <summary>Points to a CS::CSDistViewCam</summary>
    [FieldOffset(0x70)] public nint DistViewCam;
}
