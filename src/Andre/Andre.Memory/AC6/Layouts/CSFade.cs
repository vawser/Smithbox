using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSFade. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSFade")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x89)]
public unsafe struct CSFade
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x88)]
    public byte Unk_88;
}
