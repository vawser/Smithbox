using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGxLoadBalancerHelperImp</summary>
[GameClass("CS::CSGxLoadBalancerHelperImp", Vtable = 0x2BDF280, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSGxLoadBalancerHelperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Whether the renderer lowers quality under load.</summary>
    [FieldOffset(0x8)]
    [Source("E10200 copies GXLoadBalancer IsEnabled")]
    public bool IsEnabled;

    /// <summary>Current load step of the renderer.</summary>
    [FieldOffset(0xC)]
    [Source("E10200 copies GXLoadBalancer Load")]
    public int Load;

    /// <summary>Not named yet. Seen: copied to CS::CSGxLoadBalancerHelperImp+10; address passed as rcx to 1EBD710; set to 0.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;

    /// <summary>Replaces a requested value for the frame; -1 for none. No use of the result was found, so changing it may do nothing.</summary>
    [FieldOffset(0x18)]
    [Source("E10200: any value of 0 or more replaces the value requested at 14, -1 by default")]
    public int Override;

    /// <summary>The player may look wet at the current load.</summary>
    [FieldOffset(0x1C)]
    [Source("E10200: Load < LoadBalancerParam.chrWetDisablePlayer")]
    public bool IsPlayerWetAllowed;

    /// <summary>Other players may look wet at the current load.</summary>
    [FieldOffset(0x1D)]
    [Source("E10200: Load < LoadBalancerParam.chrWetDisableRemotePlayer")]
    public bool IsRemotePlayerWetAllowed;

    /// <summary>Enemies may look wet at the current load.</summary>
    [FieldOffset(0x1E)]
    [Source("E10200: Load < LoadBalancerParam.chrWetDisableEnemy")]
    public bool IsEnemyWetAllowed;
}
