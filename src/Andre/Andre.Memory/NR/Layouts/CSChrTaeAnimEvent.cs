using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrTaeAnimEvent. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrTaeAnimEvent", Vtable = 0x2C10360)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrTaeAnimEvent
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
