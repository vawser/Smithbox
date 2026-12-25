using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldBackRead</summary>
[GameClass("CS::WorldBackRead", Vtable = 0x2A81490, Size = 0x3DC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3DC0)]
public unsafe struct WorldBackRead
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); passed as rcx to E1D770.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); passed as rcx to E1D770.</summary>
    [FieldOffset(0x1F08)]
    public ulong Unk_1F08;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 650B10.</summary>
    [FieldOffset(0x3DA8)]
    public ulong Unk_3DA8;

    /// <summary>Not named yet. Seen: set to the result of 64F6C0; points to an object: reads its +0 (UInt64); passed as r9 to 650B10.</summary>
    [FieldOffset(0x3DB0)]
    public ulong Unk_3DB0;
}
