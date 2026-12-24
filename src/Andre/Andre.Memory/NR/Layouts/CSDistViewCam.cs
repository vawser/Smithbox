using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDistViewCam. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSDistViewCam", Vtable = 0x2C08B20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSDistViewCam
{
    [FieldOffset(0x0)]
    public CSPersCam Base;
}
