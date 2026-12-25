using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSActionButtonManImp. Collects the action prompts in reach of the player, shows one of them and runs it when the button is pressed.</summary>
[GameClass("CS::CSActionButtonManImp", Vtable = 0x2B4A230, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSActionButtonMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Head of the list of prompts in reach, best first.</summary>
    [FieldOffset(0x8)]
    [Source("A65F70 sorts this frame's entries into it")]
    public nint ActiveEntriesHead;

    /// <summary>Head of the list of prompts that cannot be used again yet.</summary>
    [FieldOffset(0x10)]
    [Source("A65DE0 counts down execInvalidTime of ActionButtonParam in it")]
    public nint CooldownEntriesHead;

    /// <summary>Head of the list of prompts added this frame.</summary>
    [FieldOffset(0x18)]
    [Source("A65870 adds to it, A65F70 merges it into the active list")]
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
    [Source("clears both execute requests while off")]
    public bool IsExecuteAllowed;

    /// <summary>The player may switch between prompts.</summary>
    [FieldOffset(0x2A)]
    [Source("clears the two selection requests while off")]
    public bool IsSwitchAllowed;

    /// <summary>Not named yet. Seen: copied to CS::CSFeManImp+3651; compared with 0; set to 0.</summary>
    [FieldOffset(0x2B)]
    public byte Unk_2B;

    /// <summary>ActionButtonText ID of the shown prompt, -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("copied from the selected entry")]
    public int DisplayedTextId;

    /// <summary>The shown prompt has a text of its own instead of the param's.</summary>
    [FieldOffset(0x30)]
    [Source("A64D10 copies it from the selected entry and then takes OverrideTextId for DisplayedTextId")]
    public bool HasOverrideText;

    /// <summary>Text ID of the shown prompt's own text, -1 for none.</summary>
    [FieldOffset(0x34)]
    [Source("A64D10 puts it into DisplayedTextId when HasOverrideText is set")]
    public int OverrideTextId;

    /// <summary>Not named yet. Seen: passed as xmm1 to 769120.</summary>
    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    /// <summary>Not named yet. Seen: passed as xmm0 to 769120.</summary>
    [FieldOffset(0x50)]
    public Vector4 Unk_50;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x60)]
    public nint FD4TimeTemplate_float;

    /// <summary>Seconds until prompts can run again after an event animation.</summary>
    [FieldOffset(0x68)]
    [Source("A64D10 sets it to 0.05 while the player's event animation holds prompts back and lowers it by the frame time")]
    public float EventAnimBlockTime;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x70)]
    public nint FD4TimeTemplate_float_70;

    /// <summary>How long the button has been held, in seconds.</summary>
    [FieldOffset(0x78)]
    [Source("compared with GameSystemCommonParam.actionButtonInputCancelTime")]
    public float ButtonHoldTime;

    /// <summary>A prompt has used the button press.</summary>
    [FieldOffset(0x80)]
    [Source("A65460 sets it when a prompt answers the button press; A65A90 then clears the execute requests")]
    public bool RequestTaken;

    [FieldOffset(0x81)]
    [Source("A65A90 sets it from the input, A65460 runs the selected prompt when set")]
    public bool ExecuteRequested;

    /// <summary>The button that skips a talk line was pressed; it only counts for the prompt that skips talk.</summary>
    [FieldOffset(0x82)]
    [Source("A65460 accepts it only for ActionButtonParam 6001, the prompt that skips talk, which B04600 offers while a talk text is shown")]
    public bool TalkSkipRequested;

    /// <summary>The current button press no longer runs a prompt.</summary>
    [FieldOffset(0x83)]
    [Source("set when the button is held longer than actionButtonInputCancelTime")]
    public bool InputCancelled;

    [FieldOffset(0x84)]
    [Source("set by the press check, kept by the held check")]
    public bool IsButtonHeld;

    /// <summary>An event script has turned the prompts off.</summary>
    [FieldOffset(0x85)]
    [Source("written from the Lua event proxy member 75, A656D0 refuses prompts while set")]
    public bool IsBlockedByEvent;

    [FieldOffset(0x86)]
    [Source("A66290 moves the selection forward")]
    public bool SelectNextRequested;

    [FieldOffset(0x87)]
    [Source("A66290 moves the selection back")]
    public bool SelectPreviousRequested;

    /// <summary>Debug switch that runs every prompt in reach as if the button were pressed.</summary>
    [FieldOffset(0x88)]
    [Source("A65A90 sets both execute requests while it is on; only the constructor writes it")]
    public bool ForcesExecute;

    [FieldOffset(0x90)]
    public DLPlainLightMutex DLPlainLightMutex;
}
