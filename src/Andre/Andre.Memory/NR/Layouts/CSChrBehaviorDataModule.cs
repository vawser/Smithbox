using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBehaviorDataModule. Its size isn't known: the struct ends at the last field found. Values the behaviour script and the animations set for the behaviour graph</summary>
[GameClass("CS::CSChrBehaviorDataModule", Vtable = 0x2C0F278)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x32E)]
public unsafe struct CSChrBehaviorDataModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>First of the twists the current animations ask for, stored in place. Emptied every frame.</summary>
    [FieldOffset(0x10)]
    [Source("room for 8 entries of 56 bytes: time act event 700 EnableTwistModifier adds its four limits, modifier ID, target type, priority and four minimum angles (410CA0)")]
    public nint FirstTwist;

    /// <summary>Used entries from FirstTwist on.</summary>
    [FieldOffset(0x1D8)]
    [Source("3FE3B0 raises it for each new twist, at most 8")]
    public long TwistCount;

    /// <summary>Priority of the twists in use; -1 is none yet.</summary>
    [FieldOffset(0x1E0)]
    [Source("3FE3B0 keeps the lowest priority of the twists; 3FDD50 then uses only twists with this one")]
    public short TwistPriority;

    /// <summary>An animation asks for a twist in this frame.</summary>
    [FieldOffset(0x1E2)]
    [Source("3FE3B0 sets it, 3FB720 clears it each frame")]
    public bool HasTwist;

    /// <summary>The twist doesn't change its turning direction in this frame.</summary>
    [FieldOffset(0x1E3)]
    [Source("time act event 703 FixedRotationDirection sets it (410CA0), 3FB720 clears it each frame; 403A10 hands it to the twist modifier")]
    public bool IsTwistDirectionFixed;

    /// <summary>First of the height offsets for twist modifiers, stored in place. Emptied every frame.</summary>
    [FieldOffset(0x1E8)]
    [Source("room for 8 entries of 8 bytes, a height and a modifier ID, added by time act event 702 (3FE300) and used by 3FDAC0")]
    public nint FirstTwistOffset;

    /// <summary>Used entries from FirstTwistOffset on.</summary>
    [FieldOffset(0x230)]
    [Source("3FE300 raises it, at most 8")]
    public long TwistOffsetCount;

    /// <summary>Turn in radians added to the twist's base direction.</summary>
    [FieldOffset(0x238)]
    [Source("3FE8A0 eases it to TargetTwistYaw; 3FDAC0 turns the twist's base around the vertical axis by it")]
    public float TwistYaw;

    /// <summary>Angle in radians TwistYaw moves to; 0 brings it back.</summary>
    [FieldOffset(0x23C)]
    [Source("3FE2E0 stores the angle of a time act event, turned into radians (time act event code 410CA0); the pair in ER clears it after each update, here that part of 3FE8A0 is scrambled")]
    public float TargetTwistYaw;

    /// <summary>Share of the way to TargetTwistYaw covered in 1/30 second.</summary>
    [FieldOffset(0x240)]
    [Source("3FE8A0 eases with it while TargetTwistYaw isn't 0 (3FE980); time act code 410CA0 sets it through 3FE2E0; the constructor sets 0.1 in ER, NR's isn't readable")]
    public float TwistYawRate;

    /// <summary>Share of the way back to 0 covered in 1/30 second.</summary>
    [FieldOffset(0x244)]
    [Source("3FE8A0 eases with it back to 0; time act code 410CA0 sets it through 3FE2E0; the constructor sets 0.1 in ER, NR's isn't readable")]
    public float TwistYawReturnRate;

    /// <summary>TwistYaw is in use.</summary>
    [FieldOffset(0x248)]
    [Source("3FE2E0 sets it; 3FE8A0 eases only while it is set and clears it when TwistYaw is back at 0")]
    public bool IsTwistYawActive;

    /// <summary>Multiplier for the movement in the animations.</summary>
    [FieldOffset(0x24C)]
    [Source("behaviour script act 2001 (3F6314); 3FB720 resets it to 1 each frame")]
    public float MovementScale;

    /// <summary>Turning speed in degrees per second, instead of the character's own; -1 is none.</summary>
    [FieldOffset(0x250)]
    [Source("behaviour script act 2004; 3FB720 resets it to -1 each frame")]
    public float TurnSpeed;

    /// <summary>How much of an additive damage animation is blended in.</summary>
    [FieldOffset(0x254)]
    [Source("behaviour script act 2006 (3F6A1B)")]
    public float DamageMotionBlendRatio;

    /// <summary>First of the jigglers that are faded in or out, stored in place.</summary>
    [FieldOffset(0x258)]
    [Source("room for 8 entries of 20 bytes, added by time act event 606 JiggleModifier: jiggler ID, current value, damping of the jiggler, fade-in and fade-out (3FE0F0)")]
    public nint FirstJiggler;

    /// <summary>Used entries from FirstJiggler on.</summary>
    [FieldOffset(0x300)]
    [Source("3FE0F0 raises it, 3FE6B0 lowers it when a fade is over")]
    public long JigglerCount;

    /// <summary>Flags the current animation sets for the behaviour graph, one bit for each number 0 to 63.</summary>
    [FieldOffset(0x308)]
    [Source("time act event 600 sets one bit of the 64 through 3FE0D0; 3FB720 clears them each frame")]
    public ulong AnimBehaviorFlags;

    /// <summary>Animation speed of the time act's debug speed event; 1 is normal.</summary>
    [FieldOffset(0x310)]
    [Source("time act event 603 stores its argument; 3FB720 resets it to 1 each frame")]
    public float DebugAnimSpeed;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt32); compared with 0.</summary>
    [FieldOffset(0x318)]
    public ulong Unk_318;

    /// <summary>Not named yet. Seen: compared with -1.</summary>
    [FieldOffset(0x320)]
    public uint Unk_320;

    /// <summary>Not named yet. Seen: compared with -1.</summary>
    [FieldOffset(0x324)]
    public uint Unk_324;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x328)]
    public byte Unk_328;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x329)]
    public byte Unk_329;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x32A)]
    public byte Unk_32A;

    /// <summary>Debug: turn twists off.</summary>
    [FieldOffset(0x32B)]
    [Source("403A10 hands no direction to the twist modifier while it is set")]
    public bool IsTwistDisabled;

    /// <summary>Debug: apply TwistYaw to the twist's base direction.</summary>
    [FieldOffset(0x32C)]
    [Source("3FDAC0 leaves TwistYaw out unless it is set; ER's constructor sets it, NR's isn't readable")]
    public bool UsesTwistYaw;

    /// <summary>Debug: hand TwistYaw to the behaviour graph.</summary>
    [FieldOffset(0x32D)]
    [Source("403A10 hands TwistYaw to the behaviour graph only while it is set; ER's constructor sets it, NR's isn't readable")]
    public bool SendsTwistYaw;
}
