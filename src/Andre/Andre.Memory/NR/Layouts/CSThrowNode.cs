using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSThrowNode. Throw state of a character, as the one who throws or the one who is thrown</summary>
[GameClass("CS::CSThrowNode", Vtable = 0x2C149B0, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct CSThrowNode
{
    [FieldOffset(0x0)]
    public CSPairAnimNode Base;

    /// <summary>ThrowParam row of the current throw.</summary>
    [FieldOffset(0x50)]
    [Source("function 493FD0 stores the row it looks up in ThrowParam")]
    public int ThrowParamId;

    /// <summary>ThrowParam row data of the current throw, null without one.</summary>
    [FieldOffset(0x58)]
    [Source("function EA3770 reads throwFollowingType through it, EA3BB0 tests it for null")]
    public nint ThrowParam;

    /// <summary>0 none, 1 and 2 lining up, 3 and 4 throwing, 5 and 6 killing, 7 and 8 escaping; odd for the thrower, even for the thrown.</summary>
    [FieldOffset(0x68)]
    [Source("env 281 and function 4909F0 compare it")]
    public int ThrowState;

    /// <summary>Not named yet. Seen: bits -3 tested; compared with 2; compared with 1.</summary>
    [FieldOffset(0x6C)]
    public uint Unk_6C;

    /// <summary>The throw starts only when the character is less than this many metres above or below its place</summary>
    [FieldOffset(0x70)]
    [Source("4934C0 compares it with the height difference to the character's place; the constructor sets 9999")]
    public float MaxHeightOffset;

    /// <summary>The throw starts only when the character is nearer than this to its place, in metres</summary>
    [FieldOffset(0x74)]
    [Source("4934C0 compares it with the horizontal distance to the character's place; the constructor sets 9999")]
    public float MaxDistance;

    /// <summary>The throw starts only when the character faces within this angle, in radians</summary>
    [FieldOffset(0x78)]
    [Source("4934C0 compares it with the turn left to the character's place; the constructor sets 9999")]
    public float MaxAngleOffset;

    /// <summary>Not named yet. Seen: passed as xmm0 to EA34B0; set to 1.</summary>
    [FieldOffset(0x7C)]
    public byte Unk_7C;

    [FieldOffset(0xB0)]
    public CSThrowSelfEsc* ThrowSelfEsc;

    /// <summary>HP of the grab: damage dealt to it lowers it, and at 0 the thrown character gets free.</summary>
    [FieldOffset(0xB8)]
    [Source("starts from ThrowParam.escHp; damage taken (494BC0) lowers it, not below 0, and the throw is broken at 0 (493A00)")]
    public int EscapeHp;

    /// <summary>How often the thrown character has struggled.</summary>
    [FieldOffset(0xBC)]
    [Source("env 342 reads it")]
    public int EscapeResistCount;

    /// <summary>Time in seconds in which the character can't be thrown.</summary>
    [FieldOffset(0xC0)]
    [Source("function 494250 sets 0.3 when an asset is used; 494F80 counts it down; the debug display 491C90 answers \"not possible\" for a throw while it is above 0")]
    public float ThrowBlockTimer;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xC4)]
    public byte Unk_C4;

    /// <summary>The character is held at its place beside the partner this frame.</summary>
    [FieldOffset(0xC5)]
    [Source("time act event 0 type 135 sets it through 494260 on the half that is snapped to the other, 495340 then works out its place from the partner")]
    public bool IsFollowingPartner;

    /// <summary>IsFollowingPartner of the frame before.</summary>
    [FieldOffset(0xC6)]
    [Source("update 494F80 copies IsFollowingPartner into it before clearing that")]
    public bool WasFollowingPartner;

    /// <summary>Debug switches for what is drawn about throws at this character.</summary>
    [FieldOffset(0x124)]
    [Source("debug display 491C90 joins them with the DebugDrawFlags of CSPairAnimManager and draws a part for each bit")]
    public int DebugDrawFlags;

    /// <summary>Debug filter: kind of throw to draw; 255 is none.</summary>
    [FieldOffset(0x134)]
    [Source("debug display 491C90 always draws the throws in DebugThrows whose ThrowParam.throwType is this; the constructor sets 255")]
    public byte DebugThrowType;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x139)]
    public byte Unk_139;

    /// <summary>No gravity during the throw; false unless something sets it.</summary>
    [FieldOffset(0x13A)]
    [Source("update 494F80 then sets IsGravityDisabledByAnim of the physics module while the character throws or is thrown")]
    public bool IsGravityOff;

    /// <summary>Character ID of the thrower DebugThrows was made for.</summary>
    [FieldOffset(0x140)]
    [Source("debug display 491C90 fills DebugThrows anew (491C90) when the character ID of the thrower differs from it")]
    public int DebugAttackerChrId;

    /// <summary>Allocator of the DebugThrows list.</summary>
    [FieldOffset(0x148)]
    [Source("DLVector: allocator at the start")]
    public nint DebugThrowsAllocator;

    /// <summary>First ThrowParam row that fits, for the debug display.</summary>
    [FieldOffset(0x150)]
    [Source("DLVector of ints: 491C90 adds each ThrowParam row whose AtkChrId and DefChrId fit the two characters; 491C90 draws them")]
    public nint DebugThrowsBegin;

    /// <summary>Address after the last row in DebugThrows.</summary>
    [FieldOffset(0x158)]
    [Source("DLVector: end of the used entries")]
    public nint DebugThrowsEnd;

    /// <summary>Address after the last row there is room for in DebugThrows.</summary>
    [FieldOffset(0x160)]
    [Source("DLVector: end of the buffer")]
    public nint DebugThrowsCapacityEnd;

    /// <summary>Not named yet. Seen: bits 2 tested; and FDh; and FEh.</summary>
    [FieldOffset(0x168)]
    public byte Unk_168;
}
