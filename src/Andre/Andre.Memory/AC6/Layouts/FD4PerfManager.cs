using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4PerfManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4PerfManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34)]
public unsafe struct FD4PerfManager
{
    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as rdx to 32A5D80; address passed as rdx to 3265660; add 8.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: passed as rdx to 32A5D80.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rdx to 3221E70; tested for 0.</summary>
    [FieldOffset(0x20)]
    public nint Unk_20;

    /// <summary>Not named yet. Seen: compared with argument rdx; address passed as r8 to 3266590; address passed as r8 to 3265660.</summary>
    [FieldOffset(0x28)]
    public uint Unk_28;

    /// <summary>Not named yet. Seen: passed as r8 to 32A5D80.</summary>
    [FieldOffset(0x2C)]
    public uint Unk_2C;

    /// <summary>Not named yet. Seen: passed as xmm2 to 32A9530.</summary>
    [FieldOffset(0x30)]
    public float Unk_30;
}
