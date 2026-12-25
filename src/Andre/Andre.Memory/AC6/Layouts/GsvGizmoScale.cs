using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>Gsv::GsvGizmoScale</summary>
[GameClass("Gsv::GsvGizmoScale", Vtable = 0x3AA6CE0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GsvGizmoScale
{
    [FieldOffset(0x0)]
    public GsvGizmoBase Base;
}
