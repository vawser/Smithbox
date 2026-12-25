using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrEventModule. Its size isn't known: the struct ends at the last field found. Animations asked for by events and talk scripts</summary>
[GameClass("CS::CSChrEventModule", Vtable = 0x2C10D38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x71)]
public unsafe struct CSChrEventModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Animation an event asks for; -1 is none.</summary>
    [FieldOffset(0x18)]
    [Source("42A5E0 sets it, update 42A100 plays it and sets it back to -1")]
    public int RequestedAnimId;

    /// <summary>Animation an event played last.</summary>
    [FieldOffset(0x1C)]
    [Source("update 42A100 stores the animation it started")]
    public int LastAnimId;

    /// <summary>Animation the character idles in instead of its usual one; -1 is none.</summary>
    [FieldOffset(0x20)]
    [Source("env 251 GetSpecialStayAnimID returns it (42A470); 42A570 and 42A6D0 set it and request it; state machine 251 特殊待機アニメID取得")]
    public int SpecialIdleAnimId;

    /// <summary>
    /// Bit 0: IsEventAnimStarted. An event animation started in this update (update 42A100 sets it when it starts an animation and clears it first each time)<br/>
    /// Bit 1: IsEventActionPossible. The behaviour script allows event actions (behaviour script act 138 sets it (42A5D0))<br/>
    /// </summary>
    [FieldOffset(0x24)]
    public byte Flags_24;
    public readonly bool IsEventAnimStarted => (Flags_24 >> 0 & 1) != 0;
    public readonly bool IsEventActionPossible => (Flags_24 >> 1 & 1) != 0;

    /// <summary>Message number handed to the event scripts in this frame; -1 is none.</summary>
    [FieldOffset(0x38)]
    [Source("behaviour script act 108 SendMessageIDToEvents and a time act event set it (42A640); 42A7B0 resets it to -1 each frame")]
    public int MessageId;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;
}
