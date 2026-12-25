using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4FontManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4FontManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct FD4FontManager
{
    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; passed as rcx to 2622F00; tested for 0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: passed as rcx to 28EEC10; address passed as rcx to 28F9200; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: is an index into a table; passed as rcx to 29233D0; tested for 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: set to global4F71B70+6B8.</summary>
    [FieldOffset(0x30)]
    public uint Unk_30;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; address passed as rdx to 23A93A0; passed as rcx to 2418680.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: passed as rcx to 247A9B0; passed as rcx to 2921E60; address passed as rdx to 23A9660.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: address passed as rdx to 23A9BA0; passed as rcx to 2921E60; passed as rcx to 247A8E0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: address passed as rdx to 23A9BA0; passed as rcx to 2921E60; passed as rcx to 247A8E0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; address passed as rdx to 23A9C60; passed as rcx to 28F8F80.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 50; passed as r9 to 28F9260.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5B936F8.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;
}
