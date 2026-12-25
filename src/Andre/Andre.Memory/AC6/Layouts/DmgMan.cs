using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DmgMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DmgMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCC)]
public unsafe struct DmgMan
{
    /// <summary>Not named yet. Seen: set to the result of 656214D; points to a table of 1-byte steps (UInt32); is an index into a table.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: copied to another object; set to argument rdx; tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: used in add with a calculation with a calculation with argument rdx; used in add with a calculation with argument rcx; used in add with a calculation with argument rdx.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x1C)]
    public float Unk_1C;

    /// <summary>Not named yet. Seen: points to an object: reads its +F0 (UInt64); passed as rcx to 175B950; passed as rcx to 175BB60.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to 175C2A0; passed as rdx to 175BF40 sets up or destroys CS::CSEzWorkFragment.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: passed as rdx to 99D5A0; tested for 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8A)]
    public byte Unk_8A;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8B)]
    public byte Unk_8B;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8C)]
    public byte Unk_8C;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8D)]
    public byte Unk_8D;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8E)]
    public byte Unk_8E;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x91)]
    public byte Unk_91;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x92)]
    public byte Unk_92;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x93)]
    public byte Unk_93;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x94)]
    public byte Unk_94;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0xB0)]
    public uint Unk_B0;

    /// <summary>Not named yet. Seen: used in shufps with DmgMan+C8; shufps DmgMan+C8.</summary>
    [FieldOffset(0xC8)]
    public float Unk_C8;
}
