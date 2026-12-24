using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSScaleformSystem</summary>
[GameClass("CS::CSScaleformSystem", Vtable = 0x2CB4AD8, Size = 0x1E78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E78)]
public unsafe struct CSScaleformSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x9C8)]
    public ulong Unk_9C8;

    [FieldOffset(0xBE0)]
    public ulong Unk_BE0;

    [FieldOffset(0xDC8)]
    public ushort Unk_DC8;

    [FieldOffset(0x1E28)]
    public ulong Unk_1E28;

    [FieldOffset(0x1E38)]
    public ulong Unk_1E38;
}
