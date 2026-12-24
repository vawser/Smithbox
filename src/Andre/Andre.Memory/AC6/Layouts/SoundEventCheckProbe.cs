using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SoundEventCheckProbe. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SoundEventCheckProbe")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SoundEventCheckProbe
{
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
