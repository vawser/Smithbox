using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMenuProfileSaveLoad</summary>
[GameClass("CS::CSMenuProfileSaveLoad", Vtable = 0x2C433E8, Size = 0x1088)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1088)]
public unsafe struct CSMenuProfileSaveLoad
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded CS::CSMenuSimpleSaveDataChunk&lt;1,CS::MENU_WORLD_MAP_SAVEDATA&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint MenuSimpleSaveDataChunk_1_MENU_WORLD_MAP_SAVEDATA;

    [FieldOffset(0xF28)]
    public CSMenuMarkersSaveData MenuMarkersSaveData;

    [FieldOffset(0xF78)]
    public CSMenuMarkersSaveData MenuMarkersSaveData_F78;

    /// <summary>vtable of an embedded CS::CSMenuBookmarksSaveData, whose own fields aren't traced</summary>
    [FieldOffset(0xFC8)]
    public nint MenuBookmarksSaveData;

    [FieldOffset(0x1032)]
    public byte Unk_1032;
}
