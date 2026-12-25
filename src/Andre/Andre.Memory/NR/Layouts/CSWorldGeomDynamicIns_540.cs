using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldGeomDynamicIns points to at 0x540. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomDynamicIns+540")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE)]
public unsafe struct CSWorldGeomDynamicIns_540
{
    /// <summary>Not named yet. Seen: points to an object: reads its +443 (UInt8); points to an object: reads its +273 (UInt8); points to an object: reads its +278 (UInt32).</summary>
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

    /// <summary>Not named yet. Seen: tested for 0; set to 1.</summary>
    [FieldOffset(0xB)]
    public byte Unk_B;

    /// <summary>Not named yet. Seen: set to the result of 5E7260; compared with 0; compared with the result of 5E7260.</summary>
    [FieldOffset(0xD)]
    public byte Unk_D;
}
