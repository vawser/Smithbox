using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSMenuPartsModelRend points to at 0x200. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSMenuPartsModelRend+200")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSMenuPartsModelRend_200
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: passed as rdx to 1522910; address passed as rdx to 1522910.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: compared with 0; is an index into a table.</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Not named yet. Seen: is an index into a table; compared with 0; passed as rcx to 29233D0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: address passed as rdx to 1DF90E0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSMenuPartsModelRend+200+64; is an index into a table; compared with 0.</summary>
    [FieldOffset(0x60)]
    public uint Unk_60;

    /// <summary>Not named yet. Seen: and 2f.</summary>
    [FieldOffset(0x64)]
    public uint Unk_64;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); address passed as rdx to 1DF90E0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0; compared with a calculation with CS::CSMenuPartsModelRend+200+74; is an index into a table.</summary>
    [FieldOffset(0x70)]
    public uint Unk_70;

    /// <summary>Not named yet. Seen: and 2f.</summary>
    [FieldOffset(0x74)]
    public uint Unk_74;
}
