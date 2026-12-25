using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSThrowNode. Throw state of a character, as the one who throws or the one who is thrown</summary>
[GameClass("CS::CSThrowNode", Vtable = 0x3827AC8, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSThrowNode
{
    [FieldOffset(0x0)]
    public CSPairAnimNode Base;

    /// <summary>ThrowParam row of the current throw</summary>
    [FieldOffset(0x50)]
    [Source("8F7380 stores the row it looks up in ThrowParam; 8F5D60 sets -1")]
    public int ThrowParamId;

    /// <summary>ThrowParam row data of the current throw, null without one</summary>
    [FieldOffset(0x58)]
    [Source("15CC520 reads throwFollowingType through it, 15CC940 tests it for null")]
    public nint ThrowParam;

    /// <summary>ID that belongs to ThrowParam, -1 without one</summary>
    [FieldOffset(0x60)]
    [Source("15CC570 stores the ID it looked up beside the row data")]
    public int ThrowParamDataId;

    /// <summary>0 none, 1 and 2 lining up, 3 and 4 throwing, 5 and 6 killing, 7 and 8 escaping; odd for the thrower, even for the thrown.</summary>
    [FieldOffset(0x68)]
    [Source("debug names at 4CAFDE0 for 0 to 4; 8F7380 stores 1 for the thrower and 2 for the thrown, 8F7210 stores 5 and 6 when the thrown one's HP run out (878AB0), 8F7250 stores 7 and 8 when it gets free")]
    public int ThrowState;

    /// <summary>How the character is brought to its place; with 2 the body moves at once and the model follows smoothly</summary>
    [FieldOffset(0x6C)]
    [Source("8F7380 sets 1, or 0 or 2 under other settings; with 2 function 8F7860 has the model catch up within ThrowParam.adsrobModelPosInterpolationTime")]
    public int PlaceAdjustType;

    /// <summary>Place the character was last brought to</summary>
    [FieldOffset(0x70)]
    [Source("8F7860 copies TargetPosition into it after it moved the character; 8F7700 shifts it with the world")]
    public Vector4 LastPlacedPosition;

    /// <summary>The throw starts only when the character is less than this many metres above or below its place</summary>
    [FieldOffset(0x80)]
    [Source("8F6E00 compares it with the height left from 8F8260; the constructor sets 1")]
    public float MaxHeightOffset;

    /// <summary>Largest distance in metres, height left out, at which the throw starts</summary>
    [FieldOffset(0x84)]
    [Source("8F6E00 compares it with the level distance left from 8F8260; the constructor sets 1.5")]
    public float MaxDistance;

    /// <summary>Largest angle in radians off the wanted facing at which the throw starts</summary>
    [FieldOffset(0x88)]
    [Source("8F6E00 compares it with the angle left from 8F8260; the constructor sets 0.05")]
    public float MaxAngleOffset;

    /// <summary>Not named yet. Seen: passed as xmm0 to 15CC2F0; set to 0.</summary>
    [FieldOffset(0x8C)]
    public byte Unk_8C;

    /// <summary>Counts how the player struggles in a grab; null for the others</summary>
    [FieldOffset(0xC0)]
    [Source("constructor 8F5AF0 makes it with 8FA3C0 when its flag asks for it, 8F7AF0 updates it")]
    public CSThrowSelfEsc* SelfEscape;

    /// <summary>HP of the grab: damage dealt to it lowers it, and at 0 the thrown character gets free.</summary>
    [FieldOffset(0xC8)]
    [Source("8F7380 stores the start value; damage taken (8F76D0) lowers it, and the throw is broken at 0 (8F7250)")]
    public int EscapeHp;

    /// <summary>How often the thrown character has struggled.</summary>
    [FieldOffset(0xCC)]
    [Source("update 8F7AF0 stores the answer of CSThrowSelfEsc (8FA470) here and in the partner's node")]
    public int EscapeResistCount;

    /// <summary>Time in seconds in which the character can't be thrown.</summary>
    [FieldOffset(0xD0)]
    [Source("8F7AF0 counts it down and 8F8010 answers \"not possible\" above 0")]
    public float ThrowBlockTimer;

    /// <summary>The map doesn't push the character during the throw</summary>
    [FieldOffset(0xD4)]
    [Source("8F7380 copies ThrowParam.isIgnoreMaphitAdjustThrow with 15CC8B0 in both characters, 8F7AF0 passes it on")]
    public bool IsMapHitIgnored;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xD5)]
    public byte Unk_D5;

    /// <summary>The character is held at its place beside the partner this frame</summary>
    [FieldOffset(0xD6)]
    [Source("8F7600 sets it in the character that ThrowParam moves to the partner's dummy poly, and turns its gravity off; 8F7AF0 copies it to WasFollowingPartner and clears it in each update")]
    public bool IsFollowingPartner;

    /// <summary>IsFollowingPartner of the frame before</summary>
    [FieldOffset(0xD7)]
    [Source("8F7AF0 copies IsFollowingPartner into it before clearing that")]
    public bool WasFollowingPartner;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CSThrowNode&lt;CS::CSThrowNode&gt;+F0).</summary>
    [FieldOffset(0xF0)]
    public float Unk_F0;

    [FieldOffset(0xF4)]
    public float Unk_F4;

    [FieldOffset(0xF8)]
    public float Unk_F8;

    [FieldOffset(0xFC)]
    public float Unk_FC;

    [FieldOffset(0x100)]
    public float Unk_100;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CSThrowNode&lt;CS::CSThrowNode&gt;+104).</summary>
    [FieldOffset(0x104)]
    public float Unk_104;

    [FieldOffset(0x108)]
    public float Unk_108;

    [FieldOffset(0x10C)]
    public float Unk_10C;

    [FieldOffset(0x110)]
    public float Unk_110;

    [FieldOffset(0x114)]
    public float Unk_114;

    [FieldOffset(0x118)]
    public float Unk_118;

    [FieldOffset(0x11C)]
    public float Unk_11C;

    /// <summary>Reasons that keep this character from throwing or being thrown, for the debug display</summary>
    [FieldOffset(0x120)]
    [Source("debug display 8F86C0 has 8F8010 fill it anew and prints it as the attacker's and the defender's \"ThrowMask\"")]
    public uint DebugThrowMask;

    /// <summary>
    /// Bit 0: DrawsYAxis. Debug switch: draw the vertical axis (debug text "Draw Y Axis" in 8F86C0)<br/>
    /// Bit 1: DrawsThrowPos. Debug switch: draw the place of the throw (debug text "Draw Throw Pos" in 8F86C0)<br/>
    /// Bit 2: DrawsThrowState. Debug switch: show ThrowState (debug text "Draw Throw State" in 8F86C0)<br/>
    /// Bit 3: DrawsEscapeHp. Debug switch: show EscapeHp (debug text "Draw Esc Hp" in 8F86C0)<br/>
    /// Bit 4: DrawsThrowMask. Debug switch: show DebugThrowMask (debug text "Draw Throw Mask" in 8F86C0)<br/>
    /// Bit 5: DrawsChrState. Debug switch: show the state of the character (debug text "Draw Chr Throw State" in 8F86C0)<br/>
    /// Bit 6: DrawsThrowRange. Debug switch: draw the range of normal throws (debug text for the range of normal throws in 8F86C0)<br/>
    /// </summary>
    [FieldOffset(0x124)]
    public byte Flags_124;
    public readonly bool DrawsYAxis => (Flags_124 >> 0 & 1) != 0;
    public readonly bool DrawsThrowPos => (Flags_124 >> 1 & 1) != 0;
    public readonly bool DrawsThrowState => (Flags_124 >> 2 & 1) != 0;
    public readonly bool DrawsEscapeHp => (Flags_124 >> 3 & 1) != 0;
    public readonly bool DrawsThrowMask => (Flags_124 >> 4 & 1) != 0;
    public readonly bool DrawsChrState => (Flags_124 >> 5 & 1) != 0;
    public readonly bool DrawsThrowRange => (Flags_124 >> 6 & 1) != 0;

    /// <summary>It is not checked whether something blocks the place the character is moved to</summary>
    [FieldOffset(0x129)]
    [Source("debug text \"Disable Warp Check\" in 8F86C0; 8F9A10 answers \"free\" at once while it is set; the constructor sets it")]
    public bool IsWarpCheckDisabled;

    /// <summary>Debug switch: draw the place that is checked</summary>
    [FieldOffset(0x12A)]
    [Source("debug text \"Draw Warp Check Pos\" in 8F86C0")]
    public bool DrawsWarpCheck;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x12B)]
    public byte Unk_12B;

    /// <summary>No gravity during the throw; false unless something sets it</summary>
    [FieldOffset(0x12C)]
    [Source("8F7AF0 then sets CSChrPhysicsModule.IsGravityOffByAnim while the character throws or is thrown")]
    public bool IsGravityOff;
}
