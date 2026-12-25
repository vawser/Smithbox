using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>Gsv::GsvGizmoBase</summary>
[GameClass("Gsv::GsvGizmoBase", Vtable = 0x2B858F8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct GsvGizmoBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; compared with Gsv::GsvGizmoBase+14; compared with the result of BC3DB0.</summary>
    [FieldOffset(0xE)]
    public byte Unk_E;

    /// <summary>Not named yet. Seen: compared with 0; compared with Gsv::GsvGizmoBase+14; compared with the result of BC3DB0.</summary>
    [FieldOffset(0xF)]
    public byte Unk_F;

    /// <summary>Not named yet. Seen: compared with 0; compared with Gsv::GsvGizmoBase+14; compared with the result of BC3DB0.</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0; set to 0.</summary>
    [FieldOffset(0x11)]
    public byte Unk_11;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0; set to 0.</summary>
    [FieldOffset(0x12)]
    public byte Unk_12;

    /// <summary>Not named yet. Seen: compared with 0; compared with the result of BC3DB0; tested for 0.</summary>
    [FieldOffset(0x14)]
    public byte Unk_14;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x15)]
    public byte Unk_15;
}
