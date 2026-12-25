using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationHkaPoseImporter. Brings a Havok pose into the location system</summary>
[GameClass("CS::CSFD4LocationHkaPoseImporter", Vtable = 0x2C90838, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CSFD4LocationHkaPoseImporter
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +68 (UInt32); points to an object: reads its +38 (UInt32); address passed as rcx to 17EA5A0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: and 2f; set to 80000000h.</summary>
    [FieldOffset(0x5C)]
    public uint Unk_5C;

    /// <summary>Not named yet. Seen: and 2f; set to 80000000h.</summary>
    [FieldOffset(0x6C)]
    public uint Unk_6C;

    /// <summary>Not named yet. Seen: and 2f; set to 80000000h.</summary>
    [FieldOffset(0x7C)]
    public uint Unk_7C;

    /// <summary>Start of the array's memory.</summary>
    [FieldOffset(0x88)]
    [Source("C89810 sets up a Havok array here, with its count at 90 and its room at 94")]
    public nint WorkData;

    /// <summary>Number of entries in the array at the end of the base part.</summary>
    [FieldOffset(0x90)]
    [Source("C89810 sets up a Havok array at +88 and sets this to 0 with it")]
    public int WorkCount;

    /// <summary>Room of the array with Havok's flags in the top bits.</summary>
    [FieldOffset(0x94)]
    [Source("C89810 sets the top bit (memory not owned) and tests the lower 30 bits as room")]
    public int WorkCapacityAndFlags;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 63E8168; set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;
}
