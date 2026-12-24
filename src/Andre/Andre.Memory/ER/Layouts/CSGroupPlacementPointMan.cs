using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGroupPlacementPointManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSGroupPlacementPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C0)]
public unsafe struct CSGroupPlacementPointMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x50)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x278)]
    public byte Unk_278;

    [FieldOffset(0x279)]
    public byte Unk_279;

    [FieldOffset(0x280)]
    public DLHybridStr_1_7_DLCodedStr_1 DLHybridStr_1_7_DLCodedStr_1;
}
