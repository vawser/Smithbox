using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBehaviorSyncModule. Keeps the behaviour graph in step with other players</summary>
[GameClass("CS::CSChrBehaviorSyncModule", Vtable = 0x2C10138, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrBehaviorSyncModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Time in seconds during which states from the network are ignored after a throw.</summary>
    [FieldOffset(0x18)]
    [Source("function 40A0F0 sets it from GameSystemCommonParam.ignorNetStateSyncTime_ForThrow, 40A530 counts it down")]
    public float IgnoreNetSyncTime;
}
