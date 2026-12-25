using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLSaveSession. A job that writes a save file</summary>
[GameClass("SaveLoad2::SLSaveSession", Vtable = 0x419B438, Size = 0x490)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x490)]
public unsafe struct SLSaveSession
{
    [FieldOffset(0x0)]
    public SLSession Base;

    /// <summary>The data to be saved</summary>
    [FieldOffset(0xE0)]
    [Source("constructor 2F06F60 stores its argument; 2F07280 writes from it")]
    public SLSaveContent* Content;

    /// <summary>Not named yet. Seen: compared with 2; compared with SaveLoad2::SLSession+9C; compared with 0.</summary>
    [FieldOffset(0xE8)]
    public uint Unk_E8;

    /// <summary>Asks what to do when the storage is full</summary>
    [FieldOffset(0x1B8)]
    [Source("vtable of an embedded SaveLoad2::SLNoSpaceConfirmOperation, whose own fields aren't traced")]
    public nint NoSpaceQuestion;

    /// <summary>Asks if the game is to be saved</summary>
    [FieldOffset(0x200)]
    [Source("vtable of an embedded SaveLoad2::SLSaveConfirmOperation, whose own fields aren't traced")]
    public nint SaveQuestion;

    /// <summary>Asks if the old file is to be replaced</summary>
    [FieldOffset(0x240)]
    [Source("vtable of an embedded SaveLoad2::SLOverwriteConfirmOperation, whose own fields aren't traced")]
    public nint OverwriteQuestion;

    /// <summary>Tells that saving failed</summary>
    [FieldOffset(0x288)]
    [Source("vtable of an embedded SaveLoad2::SLSaveErrorOperation, whose own fields aren't traced")]
    public nint SaveErrorNotice;

    /// <summary>Tells that the game was saved</summary>
    [FieldOffset(0x448)]
    [Source("vtable of an embedded SaveLoad2::SLSavedNotifyOperation, whose own fields aren't traced")]
    public nint SavedNotice;
}
