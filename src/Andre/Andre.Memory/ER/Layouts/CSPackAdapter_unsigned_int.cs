using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPackAdapter&lt;unsigned int&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPackAdapter<unsigned int>", Vtable = 0x2A4D3C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11)]
public unsafe struct CSPackAdapter_unsigned_int
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public byte Unk_10;
}
