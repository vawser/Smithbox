using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBlockPlayerListImp</summary>
[GameClass("CS::CSBlockPlayerListImp", Vtable = 0x2B9B8A0, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSBlockPlayerListImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>1 starting, 2 ready, 3 and up failed.</summary>
    [FieldOffset(0x28)]
    [Source("online check CADF80 needs 2 here, CADC40 waits while it is 0 or 1")]
    public int BlockListServiceState;

    [FieldOffset(0x40)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    /// <summary>Not named yet. Seen: compared with 0; passed as r8 to 11D9B0; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;
}
