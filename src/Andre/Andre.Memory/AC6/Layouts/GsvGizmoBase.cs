using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>Gsv::GsvGizmoBase</summary>
[GameClass("Gsv::GsvGizmoBase", Vtable = 0x3AA6910, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct GsvGizmoBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x14)]
    public byte Unk_14;
}
