using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationHkaPoseImporter. Brings a Havok pose into the location system</summary>
[GameClass("CS::CSFD4LocationHkaPoseImporter", Vtable = 0x2B72450, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSFD4LocationHkaPoseImporter
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +38 (UInt32); points to an object: reads its +68 (UInt32); address passed as rcx to 1656320.</summary>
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
    [Source("B4B840 sets up a Havok array here")]
    public nint WorkData;

    /// <summary>Number of entries in it.</summary>
    [FieldOffset(0x90)]
    [Source("B4B840 sets it to 0 with the array")]
    public int WorkCount;

    /// <summary>Room of the array with Havok's flags in the top bits.</summary>
    [FieldOffset(0x94)]
    [Source("B4B840 sets the top bit (memory not owned) and tests the lower 30 bits as room")]
    public int WorkCapacityAndFlags;
}
