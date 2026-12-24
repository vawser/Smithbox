using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::LodBankManImp</summary>
[GameClass("NS_SPRJ::LodBankManImp", Vtable = 0x2B90490, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct LodBankMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;
}
