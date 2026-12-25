using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrBehaviorDataModule. Values the behaviour script and the animations set for the behaviour graph</summary>
[GameClass("CS::CSChrBehaviorDataModule", Vtable = 0x2A37338, Size = 0x340)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x340)]
public unsafe struct CSChrBehaviorDataModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>First of the twists the current animations ask for, stored in place. Emptied every frame.</summary>
    [FieldOffset(0x10)]
    [Source("room for 8 entries of 56 bytes: time act event 700 EnableTwistModifier adds its four limits, modifier ID, target type, priority and four minimum angles (42A310, 4179E0)")]
    public nint FirstTwist;

    /// <summary>Used entries from FirstTwist on.</summary>
    [FieldOffset(0x1D8)]
    [Source("4179E0 raises it for each new twist, at most 8")]
    public long TwistCount;

    /// <summary>Priority of the twists in use; -1 is none yet.</summary>
    [FieldOffset(0x1E0)]
    [Source("417200 keeps the lowest priority of the twists; 416C40 then uses only twists with this one")]
    public short TwistPriority;

    /// <summary>An animation asks for a twist in this frame.</summary>
    [FieldOffset(0x1E2)]
    [Source("417200 sets it, 414C70 clears it each frame")]
    public bool HasTwist;

    /// <summary>The twist doesn't change its turning direction in this frame.</summary>
    [FieldOffset(0x1E3)]
    [Source("time act event 703 FixedRotationDirection sets it (4299C0), 414C70 clears it each frame; 41C5E0 hands it to the twist modifier")]
    public bool IsTwistDirectionFixed;

    /// <summary>First of the height offsets for twist modifiers, stored in place. Emptied every frame.</summary>
    [FieldOffset(0x1E8)]
    [Source("room for 8 entries of 8 bytes, a height and a modifier ID, added by time act event 702 (417150) and used by 4169E0")]
    public nint FirstTwistOffset;

    /// <summary>Used entries from FirstTwistOffset on.</summary>
    [FieldOffset(0x230)]
    [Source("417150 raises it, at most 8")]
    public long TwistOffsetCount;

    /// <summary>Turn in radians added to the twist's base direction.</summary>
    [FieldOffset(0x238)]
    [Source("417620 eases it to TargetTwistYaw; 4169E0 turns the twist's base around the vertical axis by it")]
    public float TwistYaw;

    /// <summary>Angle in radians TwistYaw moves to; 0 brings it back.</summary>
    [FieldOffset(0x23C)]
    [Source("417130 stores the angle of a time act event, turned into radians; 417620 clears it after each update")]
    public float TargetTwistYaw;

    /// <summary>Share of the way to TargetTwistYaw covered in 1/30 second.</summary>
    [FieldOffset(0x240)]
    [Source("417620 eases with it while TargetTwistYaw isn't 0 (417710); the constructor sets 0.1")]
    public float TwistYawRate;

    /// <summary>Share of the way back to 0 covered in 1/30 second.</summary>
    [FieldOffset(0x244)]
    [Source("417620 eases with it back to 0; the constructor sets 0.1")]
    public float TwistYawReturnRate;

    /// <summary>TwistYaw is in use.</summary>
    [FieldOffset(0x248)]
    [Source("417130 sets it; 417620 eases only while it is set and clears it when TwistYaw is back at 0")]
    public bool IsTwistYawActive;

    /// <summary>Multiplier for the movement in the animations.</summary>
    [FieldOffset(0x24C)]
    [Source("behaviour script act 2001")]
    public float MovementScale;

    /// <summary>Turning speed in degrees per second, instead of the character's own; -1 is none.</summary>
    [FieldOffset(0x250)]
    [Source("behaviour script act 2004; turning code 3C40F0 converts it from degrees and uses it before the NpcParam value unless negative")]
    public float TurnSpeed;

    /// <summary>How much of an additive damage animation is blended in.</summary>
    [FieldOffset(0x254)]
    [Source("behaviour script act 2006")]
    public float DamageMotionBlendRatio;

    /// <summary>First of the jigglers that are faded in or out, stored in place.</summary>
    [FieldOffset(0x258)]
    [Source("room for 8 entries of 20 bytes, added by time act event 606 JiggleModifier: jiggler ID, current value, damping of the jiggler, fade-in and fade-out (416F10)")]
    public nint FirstJiggler;

    /// <summary>Used entries from FirstJiggler on.</summary>
    [FieldOffset(0x300)]
    [Source("416F10 raises it, 417410 lowers it when a fade is over")]
    public long JigglerCount;

    /// <summary>Flags the current animation sets for the behaviour graph, one bit for each number 0 to 63.</summary>
    [FieldOffset(0x308)]
    [Source("time act event 600 sets a bit of it (416EF0); 414C70 clears it each frame")]
    public ulong AnimBehaviorFlags;

    /// <summary>Animation speed of the time act's debug speed event; 1 is normal.</summary>
    [FieldOffset(0x310)]
    [Source("time act event 603 stores its argument; 414C70 resets it to 1 each frame")]
    public float DebugAnimSpeed;

    /// <summary>Not named yet. Seen: is an index into a table; compared with 0; points to an object: reads its +490 (UInt64).</summary>
    [FieldOffset(0x318)]
    public ulong Unk_318;

    /// <summary>Debug: turn twists off.</summary>
    [FieldOffset(0x32B)]
    [Source("41C5E0 hands no direction to the twist modifier while it is set")]
    public bool IsTwistDisabled;

    /// <summary>Debug: apply TwistYaw to the twist's base direction.</summary>
    [FieldOffset(0x32C)]
    [Source("4169E0 leaves TwistYaw out unless it is set; the constructor sets it")]
    public bool UsesTwistYaw;

    /// <summary>Debug: hand TwistYaw to the behaviour graph.</summary>
    [FieldOffset(0x32D)]
    [Source("41C5E0 hands TwistYaw to the behaviour graph only while it is set; the constructor sets it")]
    public bool SendsTwistYaw;
}
