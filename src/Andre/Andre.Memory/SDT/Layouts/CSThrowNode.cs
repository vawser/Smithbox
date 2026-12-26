using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjChrThrowModule points to at 0x10. It has no vtable, so the game doesn't tell its name. Throw state of a character, as the one who throws or the one who is thrown: deathblows, grabs and other paired animations</summary>
[GameClass("NS_SPRJ::SprjChrThrowModule+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x290)]
public unsafe struct CSThrowNode
{
    /// <summary>Character this belongs to</summary>
    [FieldOffset(0x0)]
    [Source("803490 and 803A00 take its modules through it")]
    public ChrIns* Owner;

    /// <summary>ThrowParam row data of the current throw, 0 without one</summary>
    [FieldOffset(0x8)]
    [Source("8026B0 reads escHp through it, 803070 charaPhysicsHomingId")]
    public nint ThrowParam;

    /// <summary>ThrowParam row of the current throw</summary>
    [FieldOffset(0x10)]
    [Source("95E0B0 stores it with the row; debug text Current Throw Param ID")]
    public int ThrowParamId;

    /// <summary>0 none, 1 throwing, 2 being thrown, 3 and 4 the thrown one broke free, 5 and 6 the thrown one was killed; odd for the thrower, even for the thrown</summary>
    [FieldOffset(0x18)]
    [Source("debug text ThrowState; 7FA680 stores 1 and 2, 7FA530 stores 3 and 4, 7FA400 stores 5 and 6; 803030 writes it")]
    public byte ThrowState;

    /// <summary>HP of the grab: hits on the thrower and struggling of the thrown lower it, and at 0 the thrown character gets free</summary>
    [FieldOffset(0x1A)]
    [Source("debug text ThrowEscHp; 7FA680 starts it from ThrowParam.escHp in the node of the thrower; BDF220 lowers it there, for hits (B68FF0) and for struggling (802C30), and frees the character of PairHandle at 0")]
    public short EscapeHp;

    /// <summary>Inputs the thrown player made in this frame to break free, -1 once the struggling slackens</summary>
    [FieldOffset(0x1C)]
    [Source("debug text ThrowEscRegistCount; 803A00 stores the inputs of this frame, or -1 while StruggleRate falls, in the nodes of both characters")]
    public int EscapeResistCount;

    /// <summary>Handle of the other character of the throw</summary>
    [FieldOffset(0x20)]
    [Source("debug text Throw Pair Handle; 802950 looks the character up with it")]
    public uint PairHandle;

    /// <summary>The place for the throw came from another session</summary>
    [FieldOffset(0x24)]
    [Source("inferred: 7FAB00 sets it in both nodes after handing over places from another session (BE1660); 803A00 then works out no place itself and clears it when the throw is over")]
    public bool HasNetStartPosition;

    /// <summary>The character still has to be moved to its place beside the partner</summary>
    [FieldOffset(0x25)]
    [Source("debug text m_needAdjustMoveToPairDmy")]
    public bool NeedsMoveToPartner;

    /// <summary>The character still has to be turned towards the partner</summary>
    [FieldOffset(0x26)]
    [Source("debug text m_needAdjustTurnToPairDir")]
    public bool NeedsTurnToPartner;

    /// <summary>Where the character has to stand for the throw</summary>
    [FieldOffset(0x30)]
    [Source("803A00 stores the place worked out from the partner's dummy polygon by 8076F0")]
    public Vector4 StartPosition;

    /// <summary>Angles in radians the character has to have for the throw</summary>
    [FieldOffset(0x40)]
    [Source("803A00 stores it beside StartPosition")]
    public Vector4 StartRotation;

    /// <summary>The throw starts only when the character is less than this many metres above or below its place</summary>
    [FieldOffset(0x50)]
    [Source("debug text acceptable error height; 8028A0 compares it with the height difference")]
    public float MaxHeightOffset;

    /// <summary>The throw starts only when the character is nearer than this to its place, in metres</summary>
    [FieldOffset(0x54)]
    [Source("debug text acceptable error dist XZ plane; 8028A0")]
    public float MaxDistance;

    /// <summary>The throw starts only when the character faces within this angle, in radians</summary>
    [FieldOffset(0x58)]
    [Source("debug text acceptable error angle; 8028A0")]
    public float MaxAngleOffset;

    /// <summary>A throw is agreed on but its animation has not begun yet</summary>
    [FieldOffset(0x5D)]
    [Source("inferred: 803040 sets it when 7FA680 joins the two characters, 803070 and 8032E0 clear it when the throw begins")]
    public bool IsStartPending;

    /// <summary>The character is held at its place beside the partner this frame</summary>
    [FieldOffset(0x5E)]
    [Source("803490 copies it to WasFollowingPartner and clears it each frame, 805AC0 works the place out")]
    public bool IsFollowingPartner;

    /// <summary>IsFollowingPartner of the frame before</summary>
    [FieldOffset(0x5F)]
    [Source("803490 copies IsFollowingPartner into it before clearing that")]
    public bool WasFollowingPartner;

    /// <summary>Hold the character at its place beside the partner in this frame</summary>
    [FieldOffset(0x60)]
    [Source("debug text ThrowFollowingRequest; 803490 clears it")]
    public bool FollowRequest;

    /// <summary>Physics capsule that checks the way while the character follows its partner; 0 when not in use</summary>
    [FieldOffset(0x80)]
    [Source("802DD0 stores it and moves it to the character; debug text about the follow proxy")]
    public nint FollowProxy;

    /// <summary>Position of the character in the frame before</summary>
    [FieldOffset(0x90)]
    [Source("803490 stores the position of the character each frame while FollowProxy is there")]
    public Vector4 PreviousPosition;

    /// <summary>The character was let go beside its partner in this frame</summary>
    [FieldOffset(0xA0)]
    [Source("803490 sets it for one frame when WasFollowingPartner is set and IsFollowingPartner isn't")]
    public bool HasJustStoppedFollowing;

    /// <summary>Height the character stood at when the throw began</summary>
    [FieldOffset(0xA4)]
    [Source("803A00 stores the height of the character when it is moved to its place; 805AC0 adds GroundCorrectionMaxHeight to it")]
    public float StartHeight;

    /// <summary>How far above StartHeight ground may lie for the character to be set on it while it follows its partner, in metres</summary>
    [FieldOffset(0xA8)]
    [Source("debug text ThrowFollowingOnGroundCorrectionValidHitMaxHeight; 805AC0 adds it to StartHeight")]
    public float GroundCorrectionMaxHeight;

    /// <summary>The character is at its place for the throw, or needn't be moved</summary>
    [FieldOffset(0x130)]
    [Source("803A00 moves and turns the character only while it is 0 and sets it afterwards; 7FA680 sets it at once for a thrower that is neither moved nor turned")]
    public bool IsAdjusted;

    /// <summary>Counts the struggling of the thrown player</summary>
    [FieldOffset(0x138)]
    [Source("assert text m_pThrowSelfEsc in 807EB0")]
    public CSThrowSelfEsc* SelfEscape;

    /// <summary>Farthest the stick was moved since the last counted movement</summary>
    [FieldOffset(0x140)]
    [Source("807EB0 keeps the largest stick value and sets it to 0 when a movement counts")]
    public float StickPeak;

    /// <summary>Seconds in which throw states from other sessions are ignored</summary>
    [FieldOffset(0x144)]
    [Source("debug text ignor net sync time; 802EA0 starts it from GameSystemParam.IgnorNetStateSyncTime_ForThrow, 803A00 counts it down")]
    public float NetSyncIgnoreTimer;

    /// <summary>Time in seconds in which the character can neither throw nor be thrown</summary>
    [FieldOffset(0x148)]
    [Source("802F40 sets 0.3 when an object action gives the character its animation (6BC1B0), 803A00 counts it down; 7FF810 empties the throw mask of the thrower and 800350 that of the thrown while it runs")]
    public float ThrowBlockTimer;

    /// <summary>How hard the player struggles, 0 to 1</summary>
    [FieldOffset(0x14C)]
    [Source("803A00 replaces it with the value of 808680, which adds 0.08 for each input and takes 0.05 off each frame once there was none for half a second")]
    public float StruggleRate;

    /// <summary>Debug: print the checks made for this throw</summary>
    [FieldOffset(0x278)]
    [Source("debug text 投げ検証ログを出力するか")]
    public bool DebugLogsThrow;

    /// <summary>Debug: height difference measured at the last start, in metres</summary>
    [FieldOffset(0x27C)]
    [Source("debug text actual error height; 7FB410 stores it")]
    public float DebugHeightOffset;

    /// <summary>Debug: distance measured at the last start, in metres</summary>
    [FieldOffset(0x280)]
    [Source("debug text actual error dist XZ plane; 7FB410")]
    public float DebugDistance;

    /// <summary>Debug: angle measured at the last start, in radians</summary>
    [FieldOffset(0x284)]
    [Source("debug text actual error angle; 7FB410")]
    public float DebugAngleOffset;

    /// <summary>Debug, player only: the animation at the start of a throw is used</summary>
    [FieldOffset(0x288)]
    [Source("debug text 投げ開始アニメを有効化するか")]
    public bool DebugPlaysStartAnim;

    /// <summary>Debug switches for what is drawn about throws at this character</summary>
    [FieldOffset(0x28C)]
    [Source("806520 prints and tests a bit for each kind of drawing: axis, throw mask, position, escape HP, state")]
    public int DebugDrawFlags;
}
