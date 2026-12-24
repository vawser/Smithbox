using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMenuProfileSaveLoad</summary>
[GameClass("CS::CSMenuProfileSaveLoad", Vtable = 0x2AC7348, Size = 0x1120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1120)]
public unsafe struct CSMenuProfileSaveLoad
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded CS::CSMenuSimpleSaveDataChunk&lt;1,CS::MENU_WORLD_MAP_SAVEDATA,2&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint MenuSimpleSaveDataChunk_1_MENU_WORLD_MAP_SAVEDATA_2;

    [FieldOffset(0xFF8)]
    public CSMenuMarkersSaveData MenuMarkersSaveData;

    [FieldOffset(0x1048)]
    public CSMenuMarkersSaveData MenuMarkersSaveData_1048;

    [FieldOffset(0x1098)]
    public CSMenuBookmarksSaveData MenuBookmarksSaveData;
}
