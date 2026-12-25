using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBlockPlayerListImp</summary>
[GameClass("CS::CSBlockPlayerListImp", Vtable = 0x2CA0320, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSBlockPlayerListImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>1 starting, 2 ready, 3 and up failed.</summary>
    [FieldOffset(0x28)]
    [Source("DEC820 compares it with 2 and 3 beside the states of the user and session services")]
    public int BlockListServiceState;

    [FieldOffset(0x40)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    /// <summary>Not named yet. Seen: passed as r8 to 105DA0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;
}
