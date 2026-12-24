using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::AnibndRepositoryImp</summary>
[GameClass("NS_SPRJ::AnibndRepositoryImp", Vtable = 0x2B8C850, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct AnibndRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x90)]
    public uint Unk_90;

    [FieldOffset(0x94)]
    public uint Unk_94;

    [FieldOffset(0x98)]
    public ulong Unk_98;
}
