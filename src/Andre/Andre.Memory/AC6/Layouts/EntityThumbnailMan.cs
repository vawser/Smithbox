using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>EntityThumbnailMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("EntityThumbnailMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct EntityThumbnailMan
{
    /// <summary>Not named yet. Seen: compared with FFh; set to 2; set to 0.</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; set to 1; set to 0.</summary>
    [FieldOffset(0x11)]
    public byte Unk_11;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x12)]
    public byte Unk_12;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x13)]
    public byte Unk_13;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x14)]
    public byte Unk_14;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x16)]
    public byte Unk_16;

    /// <summary>Not named yet. Seen: passed as rdx to 3D04B0; address passed as rdx to 3D04B0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: set to the result of 3D04B0; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 621E1B8.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64); passed as rdx to 3EFF50.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: set to a calculation with the result of 300D8AC; passed as rdx to 5C4E53E.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: set to the result of 3CF800; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: set to the result of 3CF800; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: set to the result of 3CF800; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: set to the result of 5A633BB; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: copied to EntityThumbnailMan+A0; compared with EntityThumbnailMan+A0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: compared with EntityThumbnailMan+98; sub EntityThumbnailMan+98; set to EntityThumbnailMan+98.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
