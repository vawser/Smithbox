using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSLodImp</summary>
[GameClass("CS::CSLodImp", Vtable = 0x2B73558, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSLodImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Stack of the free places in the pool.</summary>
    [FieldOffset(0x8)]
    [Source("B52D50 fills 0x4000 ushort")]
    public nint FreeIndices;

    /// <summary>Number of free places left in the pool.</summary>
    [FieldOffset(0x10)]
    [Source("B52D50 starts at 0x4000; taken and returned with FreeIndices")]
    public uint FreeCount;

    /// <summary>Memory of all level of detail items.</summary>
    [FieldOffset(0x18)]
    [Source("B52D50 allocates 0x4000 items of 0x90 bytes")]
    public nint Pool;

    /// <summary>Recalculates every level of detail on the next frame.</summary>
    [FieldOffset(0x20)]
    [Source("AAC220 sets it when a cutscene ends; B536F0 treats it like a changed screen setting and clears it")]
    public bool ForceUpdate;

    [FieldOffset(0x28)]
    public CSLodImp_28* Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;
}
