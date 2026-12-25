using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>Gsv::GsvGizmoRotation</summary>
[GameClass("Gsv::GsvGizmoRotation", Vtable = 0x2C987B8, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct GsvGizmoRotation
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x9)]
    public byte Unk_9;

    [FieldOffset(0xA)]
    public byte Unk_A;

    [FieldOffset(0x14)]
    public byte Unk_14;

    /// <summary>Not named yet. Seen: returned by D0B410; asked for through D0B410 by D01FD0; tested for 0.</summary>
    [FieldOffset(0x18)]
    public byte Unk_18;
}
