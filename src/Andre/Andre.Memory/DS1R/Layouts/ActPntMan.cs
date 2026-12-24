using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::ActPntManImp</summary>
[GameClass("NS_FRPG::ActPntManImp", Vtable = 0x133F730, Size = 0x840)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x840)]
public unsafe struct ActPntMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x830)] public ulong Unk_830;
}
