using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::TexRepositoryImp</summary>
[GameClass("NS_SPRJ::TexRepositoryImp", Vtable = 0x2B5D0F0, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct TexRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x90)]
    public uint Unk_90;

    [FieldOffset(0x94)]
    public uint Unk_94;

    [FieldOffset(0x98)]
    public byte Unk_98;

    [FieldOffset(0x99)]
    public byte Unk_99;

    [FieldOffset(0x9A)]
    public byte Unk_9A;
}
