using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::ActPntManImp</summary>
[GameClass("NS_FRPG::ActPntManImp", Vtable = 0xD933F0, Size = 0x830)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x830)]
public unsafe struct ActPntMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x820)]
    public uint Unk_820;
}
