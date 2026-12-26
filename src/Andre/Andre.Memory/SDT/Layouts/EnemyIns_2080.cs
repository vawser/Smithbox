using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::EnemyIns points to at 0x2080. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::EnemyIns+2080")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct EnemyIns_2080
{
    /// <summary>Not named yet. Seen: address passed as rcx to C281B0.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: compared with 10h; set to Fh.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;
}
