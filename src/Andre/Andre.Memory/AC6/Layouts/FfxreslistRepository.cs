using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FfxreslistRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FfxreslistRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct FfxreslistRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
