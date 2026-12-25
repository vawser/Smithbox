using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSActionButtonManImp. Collects the action prompts in reach of the player, shows one of them and runs it when the button is pressed.</summary>
[GameClass("CS::CSActionButtonManImp", Vtable = 0x3A1EC50, Size = 0x118)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x118)]
public unsafe struct CSActionButtonMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Head of the list of prompts in reach, best first.</summary>
    [FieldOffset(0x8)]
    [Source("11A9570 sorts it, 11A8A40 searches it for a prompt that is already there")]
    public nint ActiveEntriesHead;

    /// <summary>Head of the list of prompts that cannot be used again yet.</summary>
    [FieldOffset(0x10)]
    [Source("11A93F0 counts down the time of each entry and takes finished ones out")]
    public nint CooldownEntriesHead;

    /// <summary>Head of the list of prompts added this frame.</summary>
    [FieldOffset(0x18)]
    [Source("11A9570 merges it into ActiveEntriesHead and clears it")]
    public nint NewEntriesHead;

    /// <summary>The prompt may be shown.</summary>
    [FieldOffset(0x20)]
    [Source("11A69C0 sets it each frame and clears it for talk, menus and other reasons")]
    public bool IsPromptVisible;

    [FieldOffset(0x21)]
    [Source("11A8E00 clears ExecuteRequested while it is off")]
    public bool IsExecuteAllowed;

    /// <summary>The prompt is shown but can't be used now.</summary>
    [FieldOffset(0x23)]
    [Source("inferred: CF9E60 hands it to the HUD beside the prompt's text and icon; 11A69C0 sets it for a state of the player's action module")]
    public bool IsPromptDimmed;

    /// <summary>Seconds until prompts can run again after an event animation.</summary>
    [FieldOffset(0x30)]
    [Source("11A69C0 sets 0.05 while the player is in an event animation and counts it down; no prompt while above 0")]
    public float EventAnimBlockTime;

    /// <summary>A prompt has used the button press.</summary>
    [FieldOffset(0x38)]
    [Source("11A7AC0 sets it when a prompt runs, 11A8E00 clears it")]
    public bool RequestTaken;

    /// <summary>The button for normal prompts was pressed.</summary>
    [FieldOffset(0x39)]
    [Source("11A8E00 sets it from the pad button, 11A7AC0 runs a prompt of the matching kind when it is set")]
    public bool ExecuteRequested;

    /// <summary>The button for the second kind of prompts was pressed.</summary>
    [FieldOffset(0x3A)]
    [Source("11A8E00 sets it from a second pad button, 11A7AC0 runs a prompt of the matching kind when it is set")]
    public bool AltExecuteRequested;

    [FieldOffset(0x3B)]
    [Source("11A8E00 sets it from the pad each frame; 11A9570 lets the hold time of a prompt grow while it is set")]
    public bool IsButtonHeld;

    [FieldOffset(0x3C)]
    [Source("11A8E00 sets it from the pad each frame; 11A9570 lets the hold time of the second kind of prompt grow while it is set")]
    public bool IsAltButtonHeld;

    /// <summary>An event script has turned the prompts off.</summary>
    [FieldOffset(0x3D)]
    [Source("the event script function AA8470 sets it; 11A8690 answers yes at once when it is set")]
    public bool IsBlockedByEvent;

    /// <summary>Debug switch that runs every prompt in reach as if the button were pressed.</summary>
    [FieldOffset(0x3E)]
    [Source("11A8E00 adds it to all four button states")]
    public bool ForcesExecute;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to D0E740.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Array of prompts that were run and wait for their events.</summary>
    [FieldOffset(0x48)]
    [Source("11A6210 (ExecActionButton) walks it")]
    public nint ExecutedPromptsBegin;

    [FieldOffset(0x50)]
    [Source("end of the same vector; D10D00 empties the array with it")]
    public nint ExecutedPromptsEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 11AA770.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: set to the result of 11A7A10; points to a table of 1-byte steps (UInt32); compared with .</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Seconds until the next prompt can run.</summary>
    [FieldOffset(0x78)]
    [Source("11A7AC0 sets 0.4 when a prompt runs, 11A69C0 counts it down")]
    public float ExecuteBlockTime;

    [FieldOffset(0x80)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0xB0)]
    public DLPlainLightMutex DLPlainLightMutex_B0;

    [FieldOffset(0xE0)]
    public DLPlainLightMutex DLPlainLightMutex_E0;
}
