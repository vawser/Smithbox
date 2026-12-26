using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMenuSystemSaveLoad</summary>
[GameClass("NS_SPRJ::CSMenuSystemSaveLoad", Vtable = 0x29F2498, Size = 0xF30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF30)]
public unsafe struct CSMenuSystemSaveLoad
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public FaceChunk FaceChunk;

    [FieldOffset(0xE70)]
    public SimpleDataChunk_1_MENU_TITLEFLOW_SAVEDATA SimpleDataChunk_1_MENU_TITLEFLOW_SAVEDATA;

    [FieldOffset(0xE98)]
    public SimpleDataChunk_3_DETAIL_STATUS_VIEW_STATE_SAVEDATA SimpleDataChunk_3_DETAIL_STATUS_VIEW_STATE_SAVEDATA;

    /// <summary>Not named yet. Seen: is an index into a table; returned by 8C0220; passed as xmm0 to 7799D0.</summary>
    [FieldOffset(0xF28)]
    public ulong Unk_F28;
}
