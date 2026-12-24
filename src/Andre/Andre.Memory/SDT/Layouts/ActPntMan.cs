using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ActPntManImp</summary>
[GameClass("NS_SPRJ::ActPntManImp", Vtable = 0x2A1D048, Size = 0x2440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2440)]
public unsafe struct ActPntMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ActPntMan_10* Unk_10;

    [FieldOffset(0x18)]
    public ActPntMan_10* Unk_18;

    [FieldOffset(0x20)]
    public ActPntMan_10* Unk_20;

    [FieldOffset(0x2430)]
    public byte Unk_2430;
}
