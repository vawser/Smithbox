using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::PlayerIns points to at 0x2158. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::PlayerIns+2158")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct PlayerIns_2158
{
    /// <summary>Not named yet. Seen: passed as rcx to E692B0; passed as rcx to E69910; passed as rcx to E67930.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: set through E72380 to the result of 1150490, by A36420 virtual NS_SPRJ::PlayerIns[500]; set to argument rdx.</summary>
    [FieldOffset(0x8)]
    public int Unk_8;

    /// <summary>Not named yet. Seen: compared with 1; compared with 2; set to NS_SPRJ::PlayerIns+2158+C.</summary>
    [FieldOffset(0xC)]
    public uint Unk_C;
}
