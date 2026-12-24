using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventActManImp</summary>
[GameClass("NS_SPRJ::SprjEventActManImp", Vtable = 0x298E600, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SprjEventActMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public byte Unk_28;

    [FieldOffset(0x30)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x54)]
    public uint Unk_54;
}
