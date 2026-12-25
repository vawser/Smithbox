using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldBlockResBase. Its size isn't known: the struct ends at the last field found. Start of the files of one map block</summary>
[GameClass("CS::WorldBlockResBase", Vtable = 0x2C2EE18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct WorldBlockResBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map block.</summary>
    [FieldOffset(0x8)]
    [Source("67A5A0 hands it to the managers that set the block up")]
    public nint BlockInfo;

    /// <summary>Not named yet. Seen: passed as rcx to C6B240; passed as rcx to F61390; passed as rcx to C6B380.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: compared with 1; compared with 0; returned by 6273D0.</summary>
    [FieldOffset(0x31)]
    public byte Unk_31;

    /// <summary>Not named yet. Seen: compared with Ah; tested for 0.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>The block's map file (MSB).</summary>
    [FieldOffset(0x40)]
    [Source("67A5A0 sets nothing up while it is null, 67D850 gives it to the navmesh loader (D6D860)")]
    public nint MsbFile;
}
