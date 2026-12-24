using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrTalkModule. Talking state of the character</summary>
[GameClass("CS::CSChrTalkModule", Vtable = 0x2C11480, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrTalkModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Talk script of the character; 0 is none.</summary>
    [FieldOffset(0x10)]
    [Source("function 42E6D0 shows it as \"conversation ID\"; 42F2A0 sets it and adds the character to CSWorldTalkMan when it is above 0")]
    public int TalkId;

    /// <summary>A conversation with the character is open.</summary>
    [FieldOffset(0x19)]
    [Source("env 1117 IsConversationEnd returns the opposite")]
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
    [Source("env 3002 GetTalkEzStateBehaviourID reads it")]
    public int TalkBehaviorId;

    /// <summary>Handle of the character to face when nothing overrides it.</summary>
    [FieldOffset(0x28)]
    [Source("function 42EE70 finds the character with it while TargetHandleOverride is -1")]
    public ulong DefaultTargetHandle;

    /// <summary>Handle of the character to face this frame; -1 is none.</summary>
    [FieldOffset(0x30)]
    [Source("function 42EE70 prefers it; 42F340 resets it to -1")]
    public ulong TargetHandleOverride;
}
