using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBlockPlayerListImp</summary>
[GameClass("CS::CSBlockPlayerListImp", Vtable = 0x2CA0320, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSBlockPlayerListImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x40)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public byte Unk_70;
}
