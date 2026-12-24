using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSDebugCam. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSDebugCam", Vtable = 0x2B693A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSDebugCam
{
    [FieldOffset(0x0)]
    public CSPersCam Base;
}
