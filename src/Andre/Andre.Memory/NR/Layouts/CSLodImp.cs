using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSLodImp</summary>
[GameClass("CS::CSLodImp", Vtable = 0x2C90EE8, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSLodImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Stack of the free places in the pool.</summary>
    [FieldOffset(0x8)]
    [Source("C94300 allocates 0x8000 bytes and fills them with 0x4000 ushort places")]
    public nint FreeIndices;

    /// <summary>Number of free places left in the pool.</summary>
    [FieldOffset(0x10)]
    [Source("C94300 starts it at 0x4000")]
    public uint FreeCount;

    /// <summary>Memory of all level of detail items.</summary>
    [FieldOffset(0x18)]
    [Source("C94300 allocates 0x240000 bytes: 0x4000 items of 0x90")]
    public nint Pool;

    [FieldOffset(0x20)]
    public CSLodImp_20* Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
