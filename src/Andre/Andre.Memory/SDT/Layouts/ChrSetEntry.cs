using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ChrIns points to at 0x18. It has no vtable, so the game doesn't tell its name. Entry of a character in its character set</summary>
[GameClass("NS_SPRJ::ChrIns+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ChrSetEntry
{
    /// <summary>Character in this slot; null when it is empty.</summary>
    [FieldOffset(0x0)]
    [Source("A07B50 returns it as the character of a slot; the slots of a character set are 38h bytes apart")]
    public ChrIns* Character;

    /// <summary>0 none, 1 preparing to load, 2 loaded, 3 being activated, 4 active, 5 being deactivated.</summary>
    [FieldOffset(0x10)]
    [Source("debug text \"Backread state\" takes its name from the table 3B063C8")]
    public int LoadState;

    /// <summary>Load state the character is going to; values as in LoadState.</summary>
    [FieldOffset(0x14)]
    [Source("debug text prints it as target")]
    public int TargetLoadState;

    /// <summary>
    /// Bit 0: IsDisabled. The character is switched off, for example by an event: it isn't updated (9F5380 sets or clears it with the update tasks and the control of the character; 7DCE60 gives no update level while set)<br/>
    /// Bit 1: IsGenerateFlagSet. The dead character can be brought back by an event script (debug text "Generate Flag"; 9FA0C0 and 9F4130 set it at death for a character with ChrIns.IsEventGenerated; 7DCE60)<br/>
    /// Bit 2: IsHidden. The character isn't shown (debug text "IsHide")<br/>
    /// </summary>
    [FieldOffset(0x20)]
    public byte Flags_20;
    public readonly bool IsDisabled => (Flags_20 >> 0 & 1) != 0;
    public readonly bool IsGenerateFlagSet => (Flags_20 >> 1 & 1) != 0;
    public readonly bool IsHidden => (Flags_20 >> 2 & 1) != 0;

    [FieldOffset(0x28)]
    [Source("A11F60 and A217A0 store the physics module of the character here")]
    public SprjChrPhysicsModule* Physics;
}
