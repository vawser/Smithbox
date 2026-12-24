using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>ScaleformTexRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("ScaleformTexRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct ScaleformTexRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}
