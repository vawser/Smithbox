using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrAboveShadowTestModule</summary>
[GameClass("CS::CSChrAboveShadowTestModule", Vtable = 0x2A34268, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSChrAboveShadowTestModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
}
