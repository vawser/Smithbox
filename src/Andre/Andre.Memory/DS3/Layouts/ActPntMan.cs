using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::ActPntManImp</summary>
[GameClass("NS_SPRJ::ActPntManImp", Vtable = 0x284A510, Size = 0x1C30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C30)]
public unsafe struct ActPntMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x1C20)]
    public ulong Unk_1C20;
}
