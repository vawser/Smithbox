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

    /// <summary>Flags of the frame before.</summary>
    [FieldOffset(0x1C)]
    [Source("function 4811D0 copies the word at 18 into it")]
    public uint PreviousFlags;
}
