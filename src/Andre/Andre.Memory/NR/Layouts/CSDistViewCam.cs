using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDistViewCam</summary>
[GameClass("CS::CSDistViewCam", Vtable = 0x2C08B20, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSDistViewCam
{
    [FieldOffset(0x0)]
    public CSPersCam Base;
}
