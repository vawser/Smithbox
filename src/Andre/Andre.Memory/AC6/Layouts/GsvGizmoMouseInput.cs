using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>Gsv::GsvGizmoMouseInput. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("Gsv::GsvGizmoMouseInput")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct GsvGizmoMouseInput
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    /// <summary>Not named yet. Seen: copied to Gsv::GsvGizmoPickController+230; copied to Gsv::GsvGizmoMouseInput+A; compared with 0.</summary>
    [FieldOffset(0x9)]
    public byte Unk_9;

    /// <summary>Not named yet. Seen: compared with 0; set to Gsv::GsvGizmoMouseInput+9.</summary>
    [FieldOffset(0xA)]
    public byte Unk_A;

    /// <summary>Not named yet. Seen: copied to Gsv::GsvGizmoMouseInput+C.</summary>
    [FieldOffset(0xB)]
    public byte Unk_B;

    /// <summary>Not named yet. Seen: copied to Gsv::GsvGizmoMouseInput+E; copied to Gsv::GsvGizmoPickController+232; compared with 0.</summary>
    [FieldOffset(0xD)]
    public byte Unk_D;

    /// <summary>Not named yet. Seen: compared with 0; set to Gsv::GsvGizmoMouseInput+D.</summary>
    [FieldOffset(0xE)]
    public byte Unk_E;

    /// <summary>Not named yet. Seen: copied to Gsv::GsvGizmoPickController+244; copied to Gsv::GsvGizmoMouseInput+18.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
