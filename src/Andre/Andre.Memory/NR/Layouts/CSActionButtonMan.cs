using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSActionButtonManImp. Collects the action prompts in reach of the player, shows one of them and runs it when the button is pressed.</summary>
[GameClass("CS::CSActionButtonManImp", Vtable = 0x2C79518, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSActionButtonMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Head of the list of prompts in reach, best first.</summary>
    [FieldOffset(0x8)]
    [Source("same use as in ER, function B8D160")]
    public nint ActiveEntriesHead;

    /// <summary>Head of the list of prompts that cannot be used again yet.</summary>
    [FieldOffset(0x10)]
    [Source("same use as in ER, function B8D160")]
    public nint CooldownEntriesHead;

    /// <summary>Head of the list of prompts added this frame.</summary>
    [FieldOffset(0x18)]
    [Source("same use as in ER, function B8D160")]
    public nint NewEntriesHead;

    /// <summary>The prompt that is shown at the moment, null for none.</summary>
    [FieldOffset(0x20)]
    [Source("the entry with the selected flag; its text is shown and it is the one that runs")]
    public nint SelectedEntry;

    /// <summary>The prompt may be shown.</summary>
    [FieldOffset(0x28)]
    [Source("HUD reads it, off during talk and menus")]
    public bool IsPromptVisible;

    [FieldOffset(0x29)]
    [Source("B8E7B0 clears both execute requests while it is off")]
    public bool IsExecuteAllowed;

    [FieldOffset(0x2A)]
    [Source("B8E7B0 clears AltExecuteRequested while it is off")]
    public bool IsAltExecuteAllowed;

    /// <summary>The player may switch between prompts.</summary>
    [FieldOffset(0x2B)]
    [Source("B8E7B0 clears the two selection requests while it is off")]
    public bool IsSwitchAllowed;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+36C1; compared with 0; set to 0.</summary>
    [FieldOffset(0x2C)]
    public byte Unk_2C;

    /// <summary>ActionButtonParam row of the shown prompt, -1 for none.</summary>
    [FieldOffset(0x30)]
    [Source("B8DE50 copies the ID of the selected entry, 7C67E0 reads the ActionButtonParam row of it (E6B060)")]
    public int DisplayedParamId;

    /// <summary>ActionButtonText ID of the shown prompt, -1 for none.</summary>
    [FieldOffset(0x34)]
    [Source("B8DE50 copies it from the selected entry, 7C67E0 of the HUD shows it")]
    public int DisplayedTextId;

    /// <summary>The shown prompt has a text of its own instead of the param's.</summary>
    [FieldOffset(0x38)]
    [Source("B8DE50 copies it from the selected entry and then takes OverrideTextId for DisplayedTextId")]
    public bool HasOverrideText;

    /// <summary>Text ID of the shown prompt's own text, -1 for none.</summary>
    [FieldOffset(0x3C)]
    [Source("B8DE50 puts it into DisplayedTextId when HasOverrideText is set and it isn't negative")]
    public int OverrideTextId;

    /// <summary>Not named yet. Seen: passed as xmm1 to 7B6A80.</summary>
    [FieldOffset(0x48)]
    public Vector4 Unk_48;

    /// <summary>Not named yet. Seen: passed as xmm0 to 7B6A80.</summary>
    [FieldOffset(0x58)]
    public Vector4 Unk_58;

    /// <summary>Item that the shown prompt is about, for the summary on the HUD.</summary>
    [FieldOffset(0x68)]
    [Source("B8DE50 copies it from the selected entry, 7C67E0 gives it to CSFeMan.ItemSummary")]
    public int DisplayedItemId;

    /// <summary>Not named yet. Seen: set to -1.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>The shown prompt has a place in the world.</summary>
    [FieldOffset(0x78)]
    [Source("7C67E0 uses PromptPosition only when it is set")]
    public bool HasPromptPosition;

    /// <summary>World position the prompt is shown at.</summary>
    [FieldOffset(0x7C)]
    [Source("B8DE50 copies it from the selected entry; 7C67E0 adds the param row's offset and turns it into a screen position")]
    public Vector3 PromptPosition;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x88)]
    public nint FD4Time;

    /// <summary>Seconds until prompts can run again after an event animation.</summary>
    [FieldOffset(0x90)]
    [Source("B8DE50 sets 0.05 while the player plays an event animation and counts it down, B8D870 runs no prompt while it is above 0")]
    public float EventAnimBlockTime;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x98)]
    public nint FD4Time_98;

    /// <summary>How long the button has been held, in seconds.</summary>
    [FieldOffset(0xA0)]
    [Source("B8E7B0 adds the frame time while the button is down and compares it with GameSystemCommonParam.unknown_2D8")]
    public float ButtonHoldTime;

    /// <summary>A prompt has used the button press.</summary>
    [FieldOffset(0xA8)]
    [Source("B8D870 sets it when a prompt answers the button press")]
    public bool RequestTaken;

    [FieldOffset(0xA9)]
    [Source("B8E7B0 sets it when the button is let go, B8D870 runs the selected prompt when set")]
    public bool ExecuteRequested;

    /// <summary>The button that skips a talk line was pressed; it only counts for the prompt that skips talk.</summary>
    [FieldOffset(0xAA)]
    [Source("B8D870 accepts it only for ActionButtonParam 6001, the prompt that skips talk, which C35830 offers while a talk text is shown")]
    public bool TalkSkipRequested;

    /// <summary>The second button of the prompt was pressed.</summary>
    [FieldOffset(0xAB)]
    [Source("B8E7B0 sets it from a second button when flag 40h of the selected entry is on; B8D870 runs the prompt for it, 5CA0B0 then handles the item in another way")]
    public bool AltExecuteRequested;

    /// <summary>The current button press no longer runs a prompt.</summary>
    [FieldOffset(0xAC)]
    [Source("B8E7B0 sets it when the button is held longer than GameSystemCommonParam.unknown_2D8 or another prompt is selected, and clears it when the button is let go")]
    public bool InputCancelled;

    [FieldOffset(0xAD)]
    [Source("B8E7B0 sets it when the button goes down and clears it when it is let go")]
    public bool IsButtonHeld;

    /// <summary>An event script has turned the prompts off.</summary>
    [FieldOffset(0xAE)]
    [Source("5BCE10 copies CSLuaEventProxy.BlocksActionPrompts here, B8D870 refuses prompts while it is set")]
    public bool IsBlockedByEvent;

    [FieldOffset(0xAF)]
    [Source("B8E7B0 sets it from one of the two selection buttons, B8EE10 moves the selection")]
    public bool SelectNextRequested;

    [FieldOffset(0xB0)]
    [Source("B8E7B0 sets it from the other selection button, B8EE10 moves the selection")]
    public bool SelectPreviousRequested;

    /// <summary>Runs every prompt in reach as if the button were pressed.</summary>
    [FieldOffset(0xB1)]
    [Source("B8E7B0 sets both execute requests while it is on")]
    public bool ForcesExecute;
}
