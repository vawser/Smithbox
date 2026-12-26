using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPauseManagerImp. Decides each frame whether the game is paused</summary>
[GameClass("NS_SPRJ::CSPauseManagerImp", Vtable = 0x2BBEBB8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSPauseManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>True while the game is paused</summary>
    [FieldOffset(0x8)]
    [Source("1173910 clears it and sets it when any node asks for a pause; debug menu text Pause in 1173B70")]
    public bool IsPaused;

    /// <summary>Start of the ring of pause requests</summary>
    [FieldOffset(0x10)]
    [Source("11737A0 links new nodes behind it; 1173910 walks the ring from it")]
    public CSPauseInsBase* FirstNode;

    /// <summary>Number of pause requests</summary>
    [FieldOffset(0x18)]
    [Source("11737A0 raises it, 1173910 lowers it when a node is finished; debug menu text ノード数")]
    public int NodeCount;

    /// <summary>Its page in the debug menu</summary>
    [FieldOffset(0x20)]
    [Source("1173B70 makes the page PauseManager, 1173B00 removes it")]
    public FD4DebugMenuItem* DebugMenu;

    /// <summary>First test switch of the debug menu that pauses the game</summary>
    [FieldOffset(0x28)]
    [Source("debug menu text テスト値１ in 1173B70; a node made by 1173A00 pauses the game while it is set")]
    public bool TestValue1;

    /// <summary>Second test switch of the debug menu that pauses the game</summary>
    [FieldOffset(0x29)]
    [Source("debug menu in 1173B70; 1173A00 makes a node that reads it")]
    public bool TestValue2;
}
