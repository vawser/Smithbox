using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSThrowNode. Throw state of a character, as the one who throws or the one who is thrown</summary>
[GameClass("CS::CSThrowNode", Vtable = 0x2A40818, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct CSThrowNode
{
    [FieldOffset(0x0)]
    public CSPairAnimNode Base;

    /// <summary>ThrowParam row of the current throw.</summary>
    [FieldOffset(0x50)]
    [Source("function 483690 stores the row it looks up in ThrowParam")]
    public int ThrowParamId;

    /// <summary>0 none, 1 and 2 lining up, 3 and 4 throwing, 5 and 6 killing, 7 and 8 escaping; odd for the thrower, even for the thrown.</summary>
    [FieldOffset(0x68)]
    [Source("env 281 and function 480DD0 compare it")]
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
    public CSThrowNode_B0* Unk_B0;

    /// <summary>HP of the grab: damage dealt to it lowers it, and at 0 the thrown character gets free.</summary>
    [FieldOffset(0xB8)]
    [Source("starts from ThrowParam.escHp; damage taken (484180) lowers it, not below 0, and the throw is broken at 0 (483120)")]
    public int EscapeHp;

    /// <summary>How often the thrown character has struggled.</summary>
    [FieldOffset(0xBC)]
    [Source("env 342 reads it")]
    public int EscapeResistCount;

    [FieldOffset(0xC0)]
    public float Unk_C0;

    [FieldOffset(0xC4)]
    public ushort Unk_C4;

    [FieldOffset(0x139)]
    public byte Unk_139;

    [FieldOffset(0x13A)]
    public byte Unk_13A;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x150)]
    public ulong Unk_150;
}
