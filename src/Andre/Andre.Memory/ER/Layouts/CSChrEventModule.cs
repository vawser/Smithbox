using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrEventModule. Animations asked for by events and talk scripts</summary>
[GameClass("CS::CSChrEventModule", Vtable = 0x2A3A378, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSChrEventModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Animation an event asks for; -1 is none.</summary>
    [FieldOffset(0x18)]
    [Source("the update plays it and sets it back to -1")]
    public int RequestedAnimId;

    /// <summary>Animation an event played last.</summary>
    [FieldOffset(0x1C)]
    [Source("the update stores the animation it started")]
    public int LastAnimId;

    [FieldOffset(0x20)]
    [Source("state machine 251 特殊待機アニメID取得")]
    public uint SpecialIdleAnimId;

    /// <summary>Command IDs events hand to the behaviour script, one for each slot; -1 is none.</summary>
    [FieldOffset(0x28)]
    [Source("getter 43AE80 answers env GetCommandIDFromEvent from it; 43B1F0 clears it to -1")]
    public fixed int EventCommandIds[9];

    /// <summary>EventCommandIds of the frame before; only the first four slots are kept up to date.</summary>
    [FieldOffset(0x4C)]
    [Source("function 43B1F0 copies the first four of EventCommandIds into it")]
    public fixed int PreviousEventCommandIds[9];
}
