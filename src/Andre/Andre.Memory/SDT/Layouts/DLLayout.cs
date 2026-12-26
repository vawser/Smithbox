using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLLG::DLLayout</summary>
[GameClass("DLLG::DLLayout", Vtable = 0x2DDFF28, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DLLayout
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the name of the layout</summary>
    [FieldOffset(0x8)]
    [Source("1AA2600 assigns its argument to it (123F00); 2678840 gives it FD4AssertLayoutName")]
    public nint NameAllocator;

    /// <summary>The name of the layout, if NameCapacity is 7; else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x10)]
    [Source("1AA2600 assigns its argument to it (123F00); 2678840 gives it FD4AssertLayoutName")]
    public fixed byte NameCharacters[16];

    /// <summary>Number of letters in the name of the layout</summary>
    [FieldOffset(0x20)]
    [Source("1AA2600 assigns its argument to it (123F00); 2678840 gives it FD4AssertLayoutName")]
    public ulong NameLength;

    /// <summary>Most letters the buffer of the name can hold; 7 while it is kept inside</summary>
    [FieldOffset(0x28)]
    [Source("1AA2600 assigns its argument to it (123F00); 2678840 gives it FD4AssertLayoutName")]
    public ulong NameCapacity;

    [FieldOffset(0x38)]
    public byte Unk_38;
}
