using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventSosSignCtrl. The player's own summon sign as events see it; left over from older games</summary>
[GameClass("CS::CSEventSosSignCtrl", Vtable = 0x3899328, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSEventSosSignCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Where the sign lies.</summary>
    [FieldOffset(0x10)]
    [Source("B18020 places the effect with it (6947E0)")]
    public Vector3 SignPosition;

    /// <summary>Radians.</summary>
    [FieldOffset(0x1C)]
    [Source("B18020 turns the effect by its Y part")]
    public Vector3 SignRotation;

    /// <summary>The player's own sign lies in the world.</summary>
    [FieldOffset(0x2A)]
    [Source("B18020 clears it and sets it after making the effect, B18260 clears it with the effect")]
    public bool IsSignPlaced;

    /// <summary>Effect of the placed sign.</summary>
    [FieldOffset(0x40)]
    [Source("B18020 creates RoleParam.mySosSignSfxId or sosSignSfxId in it, B18260 removes it")]
    public nint SignSfx;

    /// <summary>Takes the player's signs during the network test; null in the game.</summary>
    [FieldOffset(0x48)]
    [Source("TestNetStep 127D390 sets it and 127C1E0 clears it through B18460; item use BA9730 and update 14F8180 ask it through B183B0")]
    public nint TestSignManager;
}
