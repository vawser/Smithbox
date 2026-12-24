using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSChrThread</summary>
[GameClass("NS_SPRJ::CSChrThread", Vtable = 0x28A1250, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSChrThread
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSEzWork* EzWork;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
