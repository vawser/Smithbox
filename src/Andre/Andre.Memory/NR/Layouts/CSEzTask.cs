using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEzTask</summary>
[GameClass("CS::CSEzTask", Vtable = 0x2CDF610, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEzTask
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
