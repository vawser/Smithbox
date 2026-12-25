using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SoundEventCheckProbe. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SoundEventCheckProbe")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SoundEventCheckProbe
{
    /// <summary>Not named yet. Seen: passed as rcx to 3263F90; passed as rcx to 32639F0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
