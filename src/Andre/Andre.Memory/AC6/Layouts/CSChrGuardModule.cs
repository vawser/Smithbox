using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrGuardModule. Guarding with a shield of the left or right side</summary>
[GameClass("CS::CSChrGuardModule", Vtable = 0x381A4B0, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct CSChrGuardModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Character of the first guard; start of a block of 48 bytes.</summary>
    [FieldOffset(0x78)]
    [Source("constructor 89BDC0 fills it; 89D930 returns this part")]
    public nint Guard0Owner;

    /// <summary>Not named yet. Seen: compared with 0; passed as xmm2 to B9E2B0; set to 0.</summary>
    [FieldOffset(0x8C)]
    public uint Unk_8C;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: compared with the result of 89EF30; set to 0.</summary>
    [FieldOffset(0xA0)]
    public ushort Unk_A0;

    /// <summary>Not named yet. Seen: compared with 1; set to 0.</summary>
    [FieldOffset(0xA4)]
    public ulong Unk_A4;

    /// <summary>Not named yet. Seen: and 1.</summary>
    [FieldOffset(0xB8)]
    public byte Unk_B8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x10C)]
    public byte Unk_10C;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: set to the result of 8A0020; copied to another object; set to 0.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 8-byte steps (UInt64); passed as rcx to 89BCF0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Not named yet. Seen: is an index into a table; compared with a calculation with CS::CSChrGuardModule+138; add CS::CSChrGuardModule+128.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Not named yet. Seen: bits 1 tested; set to a calculation with CS::CSChrGuardModule+128; shr 1.</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>Not named yet. Seen: compared with 96h; sub 1; inc.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x140)]
    public byte Unk_140;

    /// <summary>Not named yet. Seen: bits 1 tested; shr 1; and F8h.</summary>
    [FieldOffset(0x141)]
    public byte Unk_141;
}
