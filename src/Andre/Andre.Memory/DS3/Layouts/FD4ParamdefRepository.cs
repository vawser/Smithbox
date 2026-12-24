using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4ParamdefRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4ParamdefRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct FD4ParamdefRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;
}
