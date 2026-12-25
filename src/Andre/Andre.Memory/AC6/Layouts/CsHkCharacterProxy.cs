using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CsHkCharacterProxy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CsHkCharacterProxy")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CsHkCharacterProxy
{
    /// <summary>Not named yet. Seen: passed as rcx to 1E03120; tested for 0; set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: set to FFFFFFh.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 60; points to an object: calls its virtual 160.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: passed as xmm0 to 1DF5210.</summary>
    [FieldOffset(0x80)]
    public Vector4 Unk_80;
}
