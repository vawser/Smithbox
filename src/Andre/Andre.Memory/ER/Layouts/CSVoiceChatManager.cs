using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSVoiceChatManager. Decides who can be heard over voice chat</summary>
[GameClass("CS::CSVoiceChatManager", Vtable = 0x2BA0A08, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSVoiceChatManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Voice chat is on this frame.</summary>
    [FieldOffset(0x8)]
    [Source("CBD7F0 sets it when all conditions hold")]
    public bool IsVoiceChatRunning;

    /// <summary>The player's voice chat option.</summary>
    [FieldOffset(0x9)]
    [Source("the network options menu 95B1B0 shows it, every voice chat check needs it")]
    public bool IsVoiceChatEnabled;

    /// <summary>Voice chat stays off whatever the option says.</summary>
    [FieldOffset(0xA)]
    [Source("CBD340, CBD790 and CBD7F0 all treat it as off when set")]
    public bool IsVoiceChatBlocked;
}
