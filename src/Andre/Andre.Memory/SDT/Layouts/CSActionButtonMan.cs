using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjActionButtonManImp. Collects the action prompts in reach of the player, shows one of them and runs it when the button is pressed.</summary>
[GameClass("NS_SPRJ::SprjActionButtonManImp", Vtable = 0x2B38550, Size = 0x240)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x240)]
public unsafe struct CSActionButtonMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Head of the list of prompts that the player can switch to.</summary>
    [FieldOffset(0x10)]
    [Source("EA5E30 puts the prompts of the same group that lost here, EA6010 brings the next one in when the player asks for another")]
    public nint SwitchableEntriesHead;

    /// <summary>Head of the list of prompts that were used and wait until they can be used again.</summary>
    [FieldOffset(0x18)]
    [Source("EA5F50 counts the time of each entry down and drops it at 0")]
    public nint CooldownEntriesHead;

    /// <summary>Head of the list of prompts in reach.</summary>
    [FieldOffset(0x20)]
    [Source("EA4A00 and EA5E30 walk it, debug menu EA41A0 lists it as enabled")]
    public nint ActiveEntriesHead;

    /// <summary>A prompt may be shown.</summary>
    [FieldOffset(0x28)]
    [Source("debug menu EA41A0 text 表示許可")]
    public bool IsPromptVisible;

    /// <summary>The shown prompt may be used.</summary>
    [FieldOffset(0x29)]
    [Source("debug menu EA41A0 text 実行許可; EA5B70 takes the button press back without it")]
    public bool IsExecuteAllowed;

    /// <summary>The player may switch to another prompt.</summary>
    [FieldOffset(0x2A)]
    [Source("debug menu EA41A0 text 変更許可")]
    public bool IsSwitchAllowed;

    /// <summary>The prompt is shown in grey.</summary>
    [FieldOffset(0x2B)]
    [Source("debug menu EA41A0 text 灰色表示")]
    public bool IsPromptGrey;

    /// <summary>Seconds for which prompts stay off after an event animation.</summary>
    [FieldOffset(0x38)]
    [Source("EA4BD0 sets 0.05 while an event animation holds prompts back and counts it down")]
    public float EventAnimBlockTime;

    /// <summary>Not named yet. Seen: set to the result of 95FFB0; set to 0.</summary>
    [FieldOffset(0x40)]
    public byte Unk_40;

    /// <summary>An event script has turned the prompts off.</summary>
    [FieldOffset(0x41)]
    [Source("68E370 copies SprjLuaEventProxy.BlocksActionPrompts here, EA57D0 then refuses new prompts")]
    public bool IsBlockedByEvent;

    /// <summary>The player asked for the next prompt.</summary>
    [FieldOffset(0x42)]
    [Source("EA6010 changes the shown entry when it is set")]
    public bool IsNextRequested;

    /// <summary>Uses the prompts as if the button was pressed.</summary>
    [FieldOffset(0x43)]
    [Source("debug menu EA41A0 text 強制アクション実行要求; EA5B70 treats it as a button press")]
    public bool ForcesExecute;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 8C65A0; set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>What the last button press during a talk does: 0 ends the whole conversation, 1 skips the current line.</summary>
    [FieldOffset(0x230)]
    [Source("EA5B70 stores 0 when the button to end a talk is pressed, 1 for the button to go on; A775B0 then ends all talks with 11D17B0 or sets SprjWorldTalkManImpl.IsTalkPromptUsed")]
    public int TalkSkipKind;

    /// <summary>Not named yet. Seen: compared with the result of 6C3E60; address passed as r8 to 25E1A80.</summary>
    [FieldOffset(0x234)]
    public byte Unk_234;
}
