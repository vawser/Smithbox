using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrTaeAnimEvent</summary>
[GameClass("CS::CSChrTaeAnimEvent", Vtable = 0x2A392C0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrTaeAnimEvent
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
