using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSTeamAi points to at 0x28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSTeamAi+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSTeamAi_28
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 610730.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with ; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint DLNonCopyable;
}
