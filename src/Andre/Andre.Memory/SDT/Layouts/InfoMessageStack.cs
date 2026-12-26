using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::MenuMan points to at 0x1FC0. It has no vtable, so the game doesn't tell its name. Information messages waiting to be shown</summary>
[GameClass("NS_SPRJ::MenuMan+1FC0", Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct InfoMessageStack
{
    /// <summary>Entry in use</summary>
    [FieldOffset(0x0)]
    [Source("debug menu 8B7960, current stack index")]
    public int StackIndex;

    /// <summary>Entry used last</summary>
    [FieldOffset(0x148)]
    [Source("debug menu 8B7960, last stack index")]
    public int LastStackIndex;
}
