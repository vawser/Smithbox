using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMenuSystemSaveLoad</summary>
[GameClass("CS::CSMenuSystemSaveLoad", Vtable = 0x2AC7770, Size = 0x14A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14A0)]
public unsafe struct CSMenuSystemSaveLoad
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public FaceChunk FaceChunk;

    [FieldOffset(0x11F8)]
    public CSMenuSimpleSaveDataChunk_1_MENU_TITLEFLOW_SAVEDATA_0 MenuSimpleSaveDataChunk_1_MENU_TITLEFLOW_SAVEDATA_0;

    /// <summary>vtable of an embedded CS::CSMenuSimpleSaveDataChunk&lt;3,CS::DETAIL_STATUS_VIEW_STATE_SAVEDATA,0&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1220)]
    public nint MenuSimpleSaveDataChunk_3_DETAIL_STATUS_VIEW_STATE_SAVEDATA_0;

    /// <summary>vtable of an embedded CS::CSMenuSimpleSaveDataChunk&lt;4,CS::MENU_INPUT_HISTORY,1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1328)]
    public nint MenuSimpleSaveDataChunk_4_MENU_INPUT_HISTORY_1;
}
