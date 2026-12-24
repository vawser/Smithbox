using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGrowableNodePool&lt;CS::MapIns *&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSGrowableNodePool<CS::MapIns *>", Vtable = 0x2C37220)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSGrowableNodePool_MapIns
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
}
