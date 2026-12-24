using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EnemyIns</summary>
[GameClass("CS::EnemyIns", Vtable = 0x2A49090, Size = 0x5E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5E0)]
public unsafe struct EnemyIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    [FieldOffset(0x580)]
    public ReplayManipulator* ReplayManipulator;

    [FieldOffset(0x588)]
    public NetAIManipulator* NetAIManipulator;

    [FieldOffset(0x590)]
    public RideManipulator* RideManipulator;

    [FieldOffset(0x598)]
    public ulong Unk_598;

    /// <summary>NpcThinkParam row.</summary>
    [FieldOffset(0x5A0)]
    [Source("constructor copies it from the init data (init+50)")]
    public int NpcThinkParamId;

    [FieldOffset(0x5A8)]
    public ulong Unk_5A8;

    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;

    [FieldOffset(0x5B8)]
    public byte Unk_5B8;

    [FieldOffset(0x5C0)]
    public EnemyIns* Unk_5C0;

    [FieldOffset(0x5D0)]
    public Vector4 Unk_5D0;
}
