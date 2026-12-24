using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSResidentTalkFileManImp</summary>
[GameClass("CS::CSResidentTalkFileManImp", Vtable = 0x2CDD6A8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSResidentTalkFileMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
