using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrThrowModule. Grabs, backstabs and critical hits</summary>
[GameClass("CS::CSChrThrowModule", Vtable = 0x2A404B8, Size = 0x40)]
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
    /// Bit 0: IsEscapeRequested. The animation says that the thrower lets go this frame (time act event 0 type 70 sets it)<br/>
    /// Bit 1: IsThrowDeathRequested. The animation says that the thrown character dies this frame (time act event 0 type 69 sets it; 483240 sets it too when it takes the throw over)<br/>
    /// </summary>
    [FieldOffset(0x18)]
    public byte Flags_18;
    public readonly bool IsEscapeRequested => (Flags_18 >> 0 & 1) != 0;
    public readonly bool IsThrowDeathRequested => (Flags_18 >> 1 & 1) != 0;

    /// <summary>Flags of the frame before.</summary>
    [FieldOffset(0x1C)]
    [Source("function 4811D0 copies the word at 18 into it")]
    public uint PreviousFlags;
}
