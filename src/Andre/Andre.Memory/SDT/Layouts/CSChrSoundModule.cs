using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrSoundModule. Music state of the character</summary>
[GameClass("NS_SPRJ::CSChrSoundModule", Vtable = 0x2A8B790, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrSoundModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Which part of the boss or battle music plays.</summary>
    [FieldOffset(0x10)]
    [Source("HKS act 3014 SwitchBGMState (BD36E0); EventChrEntity's 74FB20 reads it")]
    public byte BgmState;

    /// <summary>Debug: menu of the character's music state</summary>
    [FieldOffset(0x18)]
    [Source("BD3570 creates the menu about the map music")]
    public nint DebugMenu;
}
