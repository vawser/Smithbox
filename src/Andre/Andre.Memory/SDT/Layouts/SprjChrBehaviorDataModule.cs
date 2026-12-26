using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrBehaviorDataModule. Values the behaviour script and the animations set for the behaviour graph</summary>
[GameClass("NS_SPRJ::SprjChrBehaviorDataModule", Vtable = 0x2A76C20, Size = 0x3C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C0)]
public unsafe struct SprjChrBehaviorDataModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Multiplier on the movement of the animations.</summary>
    [FieldOffset(0x10)]
    [Source("HKS act 2001 SetMovementScaleMult")]
    public float MovementScale;

    /// <summary>The animation switches the twists on.</summary>
    [FieldOffset(0x14)]
    [Source("debug text \"TAEから有効設定\"; B3BF80 sets it")]
    public bool IsTwistEnabledByAnim;

    /// <summary>Twists the current animations ask for, 40 bytes each, TwistCount of them.</summary>
    [FieldOffset(0x18)]
    [Source("DLFixedVector with room for 8 entries of 40 bytes; B3BF80 adds one through B3C720 (step 28h, count at +148)")]
    public fixed byte Twists[320];

    /// <summary>Number of entries in Twists.</summary>
    [FieldOffset(0x160)]
    [Source("B3C720 raises it for each new twist, at most 8")]
    public long TwistCount;

    /// <summary>The quick stealth deathblow is allowed.</summary>
    [FieldOffset(0x169)]
    [Source("HKS act 2003 SetFastStealthThrowEnabled")]
    public bool IsFastStealthThrowEnabled;

    /// <summary>Turning speed in degrees per second, instead of the character's own; -1 is none.</summary>
    [FieldOffset(0x16C)]
    [Source("HKS act 2004 SetTurnSpeed")]
    public float TurnSpeed;

    /// <summary>How much of an additive damage animation is blended in.</summary>
    [FieldOffset(0x170)]
    [Source("HKS act 2006 SetDamageMotionBlendRatio")]
    public float DamageMotionBlendRatio;

    /// <summary>Jigglers that are faded in or out, 20 bytes each, JigglerCount of them.</summary>
    [FieldOffset(0x200)]
    [Source("room for 8 entries of 20 bytes; B3BD60 looks for the jiggler ID in them")]
    public fixed byte Jigglers[160];

    /// <summary>Number of entries in Jigglers.</summary>
    [FieldOffset(0x2A8)]
    [Source("B3BD60 raises it, at most 8; B3C160 lowers it when a fade is over")]
    public long JigglerCount;

    [FieldOffset(0x2B4)]
    public uint Unk_2B4;

    /// <summary>Answer to the script question whether the character is asked to crouch. Nothing was found that sets it.</summary>
    [FieldOffset(0x2D0)]
    [Source("HKS env 3014 HasCrouchRequest reads it as a byte (B38628); a search of the whole code for the offset shows no writer on this class")]
    public bool HasCrouchRequest;

    /// <summary>The speed of the animation may be changed.</summary>
    [FieldOffset(0x354)]
    [Source("HKS act 3020 AllowAnimSpeedChange")]
    public bool AllowsAnimSpeedChange;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (bts argument rdx); bts argument rdx; set to 0.</summary>
    [FieldOffset(0x358)]
    public ulong Unk_358;

    /// <summary>Debug: speed of the animations.</summary>
    [FieldOffset(0x360)]
    [Source("debug text \"TAE debug anim speed\"")]
    public float DebugAnimSpeed;

    /// <summary>Debug: draws the direction to the target.</summary>
    [FieldOffset(0x384)]
    [Source("debug menu of the module")]
    public bool ShowTargetDirection;

    /// <summary>Not named yet. Seen: passed as xmm1 to 19E5060; passed as xmm0 to 19E5060.</summary>
    [FieldOffset(0x390)]
    public Vector4 Unk_390;

    /// <summary>Not named yet. Seen: passed as xmm0 to 19E5060.</summary>
    [FieldOffset(0x3A0)]
    public Vector4 Unk_3A0;

    /// <summary>Debug: the body doesn't twist to look at a target.</summary>
    [FieldOffset(0x3B0)]
    [Source("debug text \"デバッグから強制OFF\"")]
    public bool IsLookAtTwistOff;
}
