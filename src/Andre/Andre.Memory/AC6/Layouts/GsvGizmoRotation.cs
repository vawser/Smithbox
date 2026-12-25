using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>Gsv::GsvGizmoRotation</summary>
[GameClass("Gsv::GsvGizmoRotation", Vtable = 0x3AA6B30, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GsvGizmoRotation
{
    [FieldOffset(0x0)]
    public GsvGizmoBase Base;

    /// <summary>Not named yet. Seen: returned by 13D2290; passed as xmm0 to 63A7B8E; asked for through 13D2290 by 13CA8B0.</summary>
    [FieldOffset(0x18)]
    public ushort Unk_18;
}
