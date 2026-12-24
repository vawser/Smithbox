using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>SprjTendencyMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SprjTendencyMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjTendencyMan
{
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
