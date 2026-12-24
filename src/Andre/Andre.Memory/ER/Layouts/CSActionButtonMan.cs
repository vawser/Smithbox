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

    [FieldOffset(0x2B)]
    public byte Unk_2B;

    /// <summary>ActionButtonText ID of the shown prompt, -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("copied from the selected entry")]
    public int DisplayedTextId;

    [FieldOffset(0x30)]
    public Vector4 Unk_30;

    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    [FieldOffset(0x50)]
    public Vector4 Unk_50;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x60)]
    public nint FD4TimeTemplate_float;

    [FieldOffset(0x68)]
    public float Unk_68;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x70)]
    public nint FD4TimeTemplate_float_70;

    /// <summary>How long the button has been held, in seconds.</summary>
    [FieldOffset(0x78)]
    [Source("compared with GameSystemCommonParam.actionButtonInputCancelTime")]
    public float ButtonHoldTime;

    [FieldOffset(0x80)]
    public byte Unk_80;

    [FieldOffset(0x81)]
    [Source("A65A90 sets it from the input, A65460 runs the selected prompt when set")]
    public bool ExecuteRequested;

    /// <summary>The button for mounting was pressed.</summary>
    [FieldOffset(0x82)]
    [Source("A65460 accepts it only for ActionButtonParam 6001")]
    public bool RideExecuteRequested;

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

    [FieldOffset(0x88)]
    public byte Unk_88;

    [FieldOffset(0x90)]
    public DLPlainLightMutex DLPlainLightMutex;
}
