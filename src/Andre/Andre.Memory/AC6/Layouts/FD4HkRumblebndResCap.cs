using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4HkRumblebndResCap. A file with controller vibrations.</summary>
[GameClass("FD4::FD4HkRumblebndResCap", Vtable = 0x42374C8, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct FD4HkRumblebndResCap
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 271C90 virtual FD4::FD4HkRumblebndResCap[28].</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4524A9.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;

    /// <summary>Number of vibrations in the file.</summary>
    [FieldOffset(0x9C)]
    [Source("322CFB0 and 322D050 search that many entries")]
    public int EntryCount;

    /// <summary>Vibrations of the file, one after the other.</summary>
    [FieldOffset(0xA0)]
    [Source("322CFB0 and 322D050 search it by the ID at the start of each 20h bytes")]
    public nint Entries;

    /// <summary>Not named yet. Seen: passed as rcx to 29233D0; tested for 0; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
