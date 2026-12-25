using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ChrAimCam. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrAimCam", Vtable = 0x37C6FF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct ChrAimCam
{
    [FieldOffset(0x0)]
    public CSPersCam Base;
}
