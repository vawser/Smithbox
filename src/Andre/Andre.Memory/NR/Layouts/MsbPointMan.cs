using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMsbPointManImp. Its size isn't known: the struct ends at the last field found. Holds the MSB points (regions) of the loaded maps</summary>
[GameClass("CS::CSMsbPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2F0)]
public unsafe struct MsbPointMan
{
    /// <summary>The areas and blocks of the loaded maps.</summary>
    [FieldOffset(0x0)]
    [Source("E54030 looks a map block up in it by map ID")]
    public WorldInfo* WorldInfo;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xB0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x2E0)]
    public ulong Unk_2E0;

    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;
}
