using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EneDatManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EneDatManImp", Vtable = 0x2C18018)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x261)]
public unsafe struct EneDatMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x230)] public uint Unk_230;
    [FieldOffset(0x238)] public ulong Unk_238;
    [FieldOffset(0x240)] public uint Unk_240;
    [FieldOffset(0x248)] public ulong Unk_248;
    [FieldOffset(0x250)] public ulong Unk_250;
    [FieldOffset(0x258)] public ulong Unk_258;
    [FieldOffset(0x260)] public byte Unk_260;
}
