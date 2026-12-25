using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTutorialViewModel</summary>
[GameClass("CS::CSTutorialViewModel", Vtable = 0x2ADA6A0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSTutorialViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>Row in TutorialParam of the message on screen, -1 for none</summary>
    [FieldOffset(0x10)]
    [Source("7EF870 compares it with the tutorial asked to close; reset to -1 by 877490")]
    public int TutorialId;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x14)]
    public byte Unk_14;

    /// <summary>Asks the tutorial message to close, 0 for no; higher values win</summary>
    [FieldOffset(0x15)]
    [Source("8774C0 keeps the highest value handed in; 877470 clears it")]
    public byte CloseRequest;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x16)]
    public byte Unk_16;
}
