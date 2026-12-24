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

    [FieldOffset(0x6C)]
    public uint Unk_6C;

    [FieldOffset(0x70)]
    public float Unk_70;

    [FieldOffset(0x74)]
    public float Unk_74;

    [FieldOffset(0x78)]
    public float Unk_78;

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

    [FieldOffset(0xC0)]
    public float Unk_C0;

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

    [FieldOffset(0x139)]
    public byte Unk_139;

    [FieldOffset(0x13A)]
    public byte Unk_13A;

    [FieldOffset(0x168)]
    public byte Unk_168;
}
