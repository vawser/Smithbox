using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>LuaDatMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("LuaDatMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct LuaDatMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
