using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSServerInterfaceImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSServerInterfaceImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSServerInterfaceImpl
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>vtable of an embedded Asterids::ASAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint ASAllocator;

    [FieldOffset(0x54)]
    public byte Unk_54;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x8C)]
    public uint Unk_8C;
}
