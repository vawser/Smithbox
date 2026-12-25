using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SoundEventCheckMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SoundEventCheckMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SoundEventCheckMan_2
{
    /// <summary>Not named yet. Seen: compared with FFh; set to 2.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0x9)]
    public byte Unk_9;

    /// <summary>Not named yet. Seen: points to an object: reads its +10 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: passed as rdx to 5F93B0C; passed as rdx to 6059978; add 30h.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
