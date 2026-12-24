using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::LodBankManImp</summary>
[GameClass("NS_SPRJ::LodBankManImp", Vtable = 0x297D4B8, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct LodBankMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x60)]
    public ulong Unk_60;
}
