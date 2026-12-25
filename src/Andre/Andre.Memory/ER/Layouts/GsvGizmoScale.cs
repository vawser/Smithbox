using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>Gsv::GsvGizmoScale</summary>
[GameClass("Gsv::GsvGizmoScale", Vtable = 0x2B85C70, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GsvGizmoScale
{
    [FieldOffset(0x0)]
    public GsvGizmoBase Base;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ushort Unk_18;
}
