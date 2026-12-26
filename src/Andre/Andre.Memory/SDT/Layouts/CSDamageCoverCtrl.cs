using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDamageCoverCtrl. Checks if the map stands between the player's character and the targets its attacks touch; used only for attacks of the local player with AtkParam.isCheckDoorPenetration</summary>
[GameClass("NS_SPRJ::CSDamageCoverCtrl", Vtable = 0x2A7C300, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSDamageCoverCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The attacking character</summary>
    [FieldOffset(0x8)]
    [Source("constructor B61420 stores its argument; 99B3F0 and 99B0E0 use the one of the attacker, B61930 casts the rays from it")]
    public ChrIns* Character;

    /// <summary>Memory source of Targets</summary>
    [FieldOffset(0x10)]
    [Source("constructor B61420 stores the allocator in front of the map")]
    public nint TargetsAllocator;

    /// <summary>The targets touched in this frame, each with the result of the check; one behind the map isn't hit</summary>
    [FieldOffset(0x18)]
    [Source("B61680 adds a target of 99B3F0 by its handle with the outermost points that were touched, B61930 casts a ray to both and stores at +30 of the entry if both are blocked; B61BA0 returns that")]
    public nint Targets;

    /// <summary>Number of targets in Targets</summary>
    [FieldOffset(0x20)]
    [Source("set to 0 with the map by constructor B61420, the element count of the map")]
    public long TargetCount;

    /// <summary>The rays for the current targets were cast</summary>
    [FieldOffset(0x28)]
    [Source("B61930 sets it when it casts the rays, B61B30 clears it with the targets; B61BA0 answers no until then")]
    public bool IsChecked;
}
