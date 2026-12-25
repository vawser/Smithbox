using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>SaveLoad2::SLSystemImpl. Its size isn't known: the struct ends at the last field found. The saving and loading library</summary>
[GameClass("SaveLoad2::SLSystemImpl", Vtable = 0x326B4D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct SLSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SLSessionManager* SLSessionManager;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 25A7C80; passed as rcx to 25A7960.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public byte Unk_18;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x19)]
    public byte Unk_19;

    /// <summary>The format that saves are written in</summary>
    [FieldOffset(0x60)]
    [Source("25A6950 destroys it when the library is closed")]
    public SLContentFormat* ContentFormat;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;
}
