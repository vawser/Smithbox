using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSVoiceChatManager. Its size isn't known: the struct ends at the last field found. Decides who can be heard over voice chat</summary>
[GameClass("CS::CSVoiceChatManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct CSVoiceChatManager
{
    /// <summary>Everything needed for voice chat is given this frame.</summary>
    [FieldOffset(0x8)]
    [Source("1508390 stores the answer of 1508250 here every update")]
    public bool IsVoiceChatRunning;

    /// <summary>The player's voice chat option.</summary>
    [FieldOffset(0x9)]
    [Source("the network options DDE310 and DDE6A0 set it, 1508250 and 1507E40 stop when it is 0")]
    public bool IsVoiceChatEnabled;

    /// <summary>Voice chat stays off whatever the option says.</summary>
    [FieldOffset(0xA)]
    [Source("1508250 lets nobody speak while it is set")]
    public bool IsVoiceChatBlocked;

    /// <summary>No voice chat between the end of an arena match and the next map.</summary>
    [FieldOffset(0xB)]
    [Source("the ends of an arena match 111B710 and 1128BC0 set it, 114A740 clears it when the next map is loaded, 1508250 lets nobody speak while it is set")]
    public bool IsVoiceChatPaused;
}
