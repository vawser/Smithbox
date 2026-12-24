using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLUT::DLReferenceCountObject</summary>
[GameClass("DLUT::DLReferenceCountObject", Vtable = 0x2BDAF00, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct DLReferenceCountObject
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x24)] public uint Unk_24;
    [FieldOffset(0x28)] public ulong Unk_28;
}
