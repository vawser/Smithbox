using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrThrowModule. Grabs, backstabs and critical hits</summary>
[GameClass("CS::CSChrThrowModule", Vtable = 0x2C14908, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrThrowModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Throw state of the character.</summary>
    [FieldOffset(0x10)]
    [Source("constructor")]
    public CSThrowNode* ThrowNode;

    /// <summary>
    /// Bit 0: IsEscapeRequested. The animation says that the thrower lets go this frame (time act event 0 type 70 sets it (40E1A8), 490EF0 moves the flags to 1C and clears them)<br/>
    /// Bit 1: IsThrowDeathRequested. The animation says that the thrown character dies this frame (time act event 0 type 69 sets it (40E167), 490EF0 moves the flags to 1C and clears them)<br/>
    /// </summary>
    [FieldOffset(0x18)]
    public byte Flags_18;
    public readonly bool IsEscapeRequested => (Flags_18 >> 0 & 1) != 0;
    public readonly bool IsThrowDeathRequested => (Flags_18 >> 1 & 1) != 0;

    /// <summary>
    /// Bit 0: ThrowEscaped (state machine 275 投げ抜けされたか？)<br/>
    /// Bit 1: DiedInThrow (state machine 276 自分が投げ死亡したか？)<br/>
    /// </summary>
    [FieldOffset(0x1C)]
    public uint Flags_1C;
    public readonly bool ThrowEscaped => (Flags_1C >> 0 & 1) != 0;
    public readonly bool DiedInThrow => (Flags_1C >> 1 & 1) != 0;
}
