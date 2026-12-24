using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSVoiceChatManager. Decides who can be heard over voice chat</summary>
[GameClass("CS::CSVoiceChatManager", Vtable = 0x2CA29F0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSVoiceChatManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Voice chat is on this frame.</summary>
    [FieldOffset(0x8)]
    [Source("E01840 sets it when all conditions hold")]
    public bool IsVoiceChatRunning;

    /// <summary>The player's voice chat option.</summary>
    [FieldOffset(0x9)]
    [Source("the network options menu A205B0 shows it, voice chat checks E01530 and E01810 need it")]
    public bool IsVoiceChatEnabled;

    /// <summary>Voice chat stays off whatever the option says.</summary>
    [FieldOffset(0xA)]
    [Source("E01530, E01810 and E01840 all treat it as off when set")]
    public bool IsVoiceChatBlocked;
}
