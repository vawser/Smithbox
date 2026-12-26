using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSVoiceChatManager. Decides who can be heard over voice chat</summary>
[GameClass("NS_SPRJ::CSVoiceChatManager", Vtable = 0x2B864C8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSVoiceChatManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Voice chat is on this frame.</summary>
    [FieldOffset(0x8)]
    [Source("1062EB0 sets it when all conditions hold")]
    public bool IsVoiceChatRunning;

    /// <summary>Voice chat is allowed for this player.</summary>
    [FieldOffset(0x9)]
    [Source("E04D50 sets it, debug text of 10627E0 for permission by parental control and the like, 10625C0 reads it")]
    public bool IsVoiceChatEnabled;

    /// <summary>Voice chat stays off whatever IsVoiceChatEnabled says.</summary>
    [FieldOffset(0xA)]
    [Source("debug text of 10627E0 for restriction mode; 10625C0, 1062E30 and 1062EB0 all treat voice chat as off while it is set")]
    public bool IsVoiceChatBlocked;
}
