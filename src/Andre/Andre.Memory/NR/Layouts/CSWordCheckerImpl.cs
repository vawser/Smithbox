using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWordCheckerImpl</summary>
[GameClass("CS::CSWordCheckerImpl", Vtable = 0x2CA2A58, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSWordCheckerImpl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSWordCheckerImpl_8* Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
}
