using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXWorld points to at 0x38. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXWorld+38")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x208)]
public unsafe struct GXWorld_38
{
    /// <summary>Not named yet. Seen: passed as r8 to 1EBD430.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: set to a new object of 60h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of GXSR::GXWorld+38+8.</summary>
    [FieldOffset(0x8)]
    public nint Unk_8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint DLNonCopyable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: set to the result of 1AB4D80; passed as r9 to 1AAF370; passed as r9 to 251FE40.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: sub GXSR::GXWorld+38+48; set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1AB50E0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>vtable of an embedded GXBS::Tasks::IGXForTask, whose own fields aren't traced</summary>
    [FieldOffset(0xB8)]
    public nint IGXForTask;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;
}
