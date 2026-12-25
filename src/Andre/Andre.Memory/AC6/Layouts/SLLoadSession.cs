using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLLoadSession. A job that reads a save file</summary>
[GameClass("SaveLoad2::SLLoadSession", Vtable = 0x419B4F8, Size = 0x480)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x480)]
public unsafe struct SLLoadSession
{
    [FieldOffset(0x0)]
    public SLSession Base;

    /// <summary>Where the loaded data go</summary>
    [FieldOffset(0xE0)]
    [Source("constructor 2F07F50 stores its argument; 2F081F0 reads into it")]
    public SLLoadContent* Content;

    /// <summary>Not named yet. Seen: compared with 2; compared with SaveLoad2::SLSession+9C; compared with 0.</summary>
    [FieldOffset(0xE8)]
    public uint Unk_E8;

    /// <summary>Asks if the file is to be loaded</summary>
    [FieldOffset(0x1B0)]
    [Source("vtable of an embedded SaveLoad2::SLLoadConfirmOperation, whose own fields aren't traced")]
    public nint LoadQuestion;

    /// <summary>Tells that loading failed</summary>
    [FieldOffset(0x1F8)]
    [Source("vtable of an embedded SaveLoad2::SLLoadErrorOperation, whose own fields aren't traced")]
    public nint LoadErrorNotice;

    /// <summary>Tells that the file is damaged</summary>
    [FieldOffset(0x238)]
    [Source("vtable of an embedded SaveLoad2::SLBrokenFileErrorOperation, whose own fields aren't traced")]
    public nint BrokenFileNotice;

    /// <summary>Tells that there is no file</summary>
    [FieldOffset(0x278)]
    [Source("vtable of an embedded SaveLoad2::SLNoFileErrorOperation, whose own fields aren't traced")]
    public nint NoFileNotice;

    /// <summary>Tells that the file was loaded</summary>
    [FieldOffset(0x438)]
    [Source("vtable of an embedded SaveLoad2::SLLoadedNotifyOperation, whose own fields aren't traced")]
    public nint LoadedNotice;
}
