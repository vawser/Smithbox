using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>Gsv::GsvGizmoMouseInput</summary>
[GameClass("Gsv::GsvGizmoMouseInput", Vtable = 0x2B85848, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GsvGizmoMouseInput
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    /// <summary>Not named yet. Seen: copied to Gsv::GsvGizmoMouseInput+A.</summary>
    [FieldOffset(0x9)]
    public byte Unk_9;

    /// <summary>Not named yet. Seen: copied to Gsv::GsvGizmoMouseInput+C.</summary>
    [FieldOffset(0xB)]
    public byte Unk_B;

    /// <summary>Not named yet. Seen: copied to Gsv::GsvGizmoMouseInput+E; returned by BC3D70; passed as xmm0 to BC3DB0.</summary>
    [FieldOffset(0xD)]
    public byte Unk_D;

    /// <summary>Not named yet. Seen: copied to Gsv::GsvGizmoPickController+244; copied to Gsv::GsvGizmoMouseInput+18.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
