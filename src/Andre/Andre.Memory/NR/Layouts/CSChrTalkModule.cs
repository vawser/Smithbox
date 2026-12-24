using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrTalkModule</summary>
[GameClass("CS::CSChrTalkModule", Vtable = 0x2C11480, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrTalkModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
}
