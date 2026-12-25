using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldGeomDynamicIns points to at 0x530. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomDynamicIns+530")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE)]
public unsafe struct CSWorldGeomDynamicIns_530
{
    /// <summary>Not named yet. Seen: points to an object: reads its +433 (UInt8); points to an object: reads its +10 (UInt64); points to an object: reads its +264 (UInt8).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    /// <summary>Not named yet. Seen: tested for 0; set to 1.</summary>
    [FieldOffset(0x9)]
    public byte Unk_9;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0xA)]
    public byte Unk_A;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0xB)]
    public byte Unk_B;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0.</summary>
    [FieldOffset(0xD)]
    public byte Unk_D;
}
