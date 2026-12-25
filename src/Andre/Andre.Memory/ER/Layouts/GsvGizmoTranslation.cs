using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>Gsv::GsvGizmoTranslation</summary>
[GameClass("Gsv::GsvGizmoTranslation", Vtable = 0x2B85E30, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct GsvGizmoTranslation
{
    [FieldOffset(0x0)]
    public GsvGizmoBase Base;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x18)]
    public byte Unk_18;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x19)]
    public byte Unk_19;

    /// <summary>Not named yet. Seen: used in shufps with Gsv::GsvGizmoTranslation+20; shufps Gsv::GsvGizmoTranslation+20.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
