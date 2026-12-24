using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrBehaviorSyncModule. Keeps the behaviour graph in step with other players</summary>
[GameClass("CS::CSChrBehaviorSyncModule", Vtable = 0x2A38C88, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrBehaviorSyncModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Time in seconds during which states from the network are ignored after a throw.</summary>
    [FieldOffset(0x18)]
    [Source("function 423AE0 sets it from GameSystemCommonParam.ignorNetStateSyncTime_ForThrow, 4240B0 counts it down")]
    public float IgnoreNetSyncTime;
}
