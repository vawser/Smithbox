using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrTalkModule. Conversation state for the talk script and the behaviour script</summary>
[GameClass("NS_SPRJ::SprjChrTalkModule", Vtable = 0x2A8D448, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjChrTalkModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>A conversation is going on.</summary>
    [FieldOffset(0x11)]
    [Source("11CBE50 sets it, ESD command 71 clears it; HKS env 1117 IsConversationEnd")]
    public bool IsTalking;

    /// <summary>Talk animation the behaviour script is in.</summary>
    [FieldOffset(0x14)]
    [Source("HKS act 3029 SetTalkAnimState; an ESD function reads it")]
    public int TalkAnimState;

    /// <summary>Animation the talk script asks for; -1 none.</summary>
    [FieldOffset(0x18)]
    [Source("HKS env 3054 GetTalkEzStateBehaviorRefID")]
    public int TalkBehaviorRefId;

    /// <summary>Character to look at in the conversation.</summary>
    [FieldOffset(0x1C)]
    [Source("the talk script sets it (BDB2C0)")]
    public int LookTargetHandle;

    /// <summary>Character that hit this one last; -1 none.</summary>
    [FieldOffset(0x24)]
    [Source("BDB220 stores it; B6E150 calls it on the character that is hit")]
    public int LastAttackerHandle;

    /// <summary>The mouth is to move.</summary>
    [FieldOffset(0x28)]
    [Source("HKS env 3058 GetLipSyncRequest")]
    public bool HasLipSyncRequest;
}
