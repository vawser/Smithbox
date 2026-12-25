using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrAimCam</summary>
[GameClass("CS::ChrAimCam", Vtable = 0x2C07D30, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct ChrAimCam
{
    [FieldOffset(0x0)]
    public CSPersCam Base;
}
