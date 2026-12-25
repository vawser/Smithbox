using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::GeomAttachSys. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::GeomAttachSys", Vtable = 0x38B5F38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GeomAttachSys
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to A3E260.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with CS::GeomAttachSys+20; points to an object: reads its +10 (UInt64); add 18h.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::GeomAttachSys+18; compared with CS::GeomAttachSys+18; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: sub CS::GeomAttachSys+18; set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
