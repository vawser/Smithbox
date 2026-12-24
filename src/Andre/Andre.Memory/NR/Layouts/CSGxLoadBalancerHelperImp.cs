using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGxLoadBalancerHelperImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSGxLoadBalancerHelperImp", Vtable = 0x2CC51F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x13)]
public unsafe struct CSGxLoadBalancerHelperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Whether the renderer lowers quality under load.</summary>
    [FieldOffset(0x8)]
    [Source("F516C0 copies GXLoadBalancer IsEnabled")]
    public bool IsEnabled;

    /// <summary>Current load step of the renderer.</summary>
    [FieldOffset(0xC)]
    [Source("F516C0 copies GXLoadBalancer Load")]
    public int Load;

    /// <summary>The player may look wet at the current load.</summary>
    [FieldOffset(0x10)]
    [Source("F516C0: Load < LoadBalancerParam.chrWetDisablePlayer, read by E90C00 at row byte 2D")]
    public bool IsPlayerWetAllowed;

    /// <summary>Other players may look wet at the current load.</summary>
    [FieldOffset(0x11)]
    [Source("F516C0: Load < LoadBalancerParam.chrWetDisableRemotePlayer, read by E90C20 between the player and enemy limits")]
    public bool IsRemotePlayerWetAllowed;

    /// <summary>Enemies may look wet at the current load.</summary>
    [FieldOffset(0x12)]
    [Source("F516C0: Load < LoadBalancerParam.chrWetDisableEnemy, read by E90BE0 at row byte 2F")]
    public bool IsEnemyWetAllowed;
}
