using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSTutorialViewModel. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSTutorialViewModel")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19)]
public unsafe struct CSTutorialViewModel
{
    /// <summary>Row in TutorialParam of the message on screen</summary>
    [FieldOffset(0x14)]
    [Source("D83A20 compares it with PendingTutorialId; when the same message is still on screen it is asked to close first")]
    public int TutorialId;

    /// <summary>Asks the tutorial message to close, 0 for no; higher values win</summary>
    [FieldOffset(0x18)]
    [Source("F04040 keeps the higher of this and the value handed in")]
    public byte CloseRequest;
}
