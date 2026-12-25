using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>Gsv::GsvGizmoTranslation. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("Gsv::GsvGizmoTranslation", Vtable = 0x3AA6EC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GsvGizmoTranslation
{
    [FieldOffset(0x0)]
    public GsvGizmoBase Base;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ushort Unk_18;

    /// <summary>Not named yet. Seen: used in shufps with Gsv::GsvGizmoTranslation+20; shufps Gsv::GsvGizmoTranslation+20.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;
}
