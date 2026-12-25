using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrTalkModule. Talking state of the character</summary>
[GameClass("CS::CSChrTalkModule", Vtable = 0x2A3B360, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrTalkModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Talk script of the character; 0 is none.</summary>
    [FieldOffset(0x10)]
    [Source("function 43F9E0 stores it and adds the character to CSWorldTalkMan when it is above 0")]
    public int TalkId;

    /// <summary>A conversation with the character is open.</summary>
    [FieldOffset(0x19)]
    [Source("env 1117 reads it")]
    public bool IsConversationActive;

    /// <summary>The character is saying a line.</summary>
    [FieldOffset(0x1A)]
    [Source("env 3000 reads it")]
    public bool IsSpeaking;

    /// <summary>Talk animation state the behaviour script reports; reset each frame.</summary>
    [FieldOffset(0x1C)]
    [Source("behaviour script act 2028 sets it")]
    public int TalkAnimState;

    /// <summary>Behaviour ID the talk script asks for; -1 is none.</summary>
    [FieldOffset(0x20)]
    [Source("env 3002 GetEzStateBehaviorId reads it; 401490 sets it back to -1")]
    public int TalkBehaviorId;

    /// <summary>Handle of the character to face when nothing overrides it.</summary>
    [FieldOffset(0x28)]
    [Source("function 43F670 returns it when TargetHandleOverride is -1, 41D1CE uses the character in the behaviour graph update")]
    public ulong DefaultTargetHandle;

    /// <summary>Handle of the character to face this frame; -1 is none.</summary>
    [FieldOffset(0x30)]
    [Source("function 43F670 prefers it; 43FA80 sets it back to -1 each frame")]
    public ulong TargetHandleOverride;
}
