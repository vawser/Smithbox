using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>Gsv::GsvGizmoRotation</summary>
[GameClass("Gsv::GsvGizmoRotation", Vtable = 0x2B85AD0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct GsvGizmoRotation
{
    [FieldOffset(0x0)]
    public GsvGizmoBase Base;

    /// <summary>Not named yet. Seen: compared with 0; returned by BCA5F0; asked for through BCA5F0 by BC23B0.</summary>
    [FieldOffset(0x18)]
    public byte Unk_18;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x19)]
    public byte Unk_19;

    /// <summary>Not named yet. Seen: used in shufps with Gsv::GsvGizmoRotation+20; shufps Gsv::GsvGizmoRotation+20; used in addps with Gsv::GsvGizmoRotation+20.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    [FieldOffset(0x30)]
    public float Unk_30;

    [FieldOffset(0x34)]
    public float Unk_34;

    [FieldOffset(0x38)]
    public float Unk_38;

    [FieldOffset(0x3C)]
    public float Unk_3C;
}
