using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSMenuSystemSaveLoad</summary>
[GameClass("NS_SPRJ::CSMenuSystemSaveLoad", Vtable = 0x2815C28, Size = 0xF70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF70)]
public unsafe struct CSMenuSystemSaveLoad
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ushort Unk_8;

    [FieldOffset(0xA)]
    public ushort Unk_A;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public FaceChunk FaceChunk;

    /// <summary>vtable of an embedded NS_SPRJ::CSMenuSystemSaveLoad::SimpleDataChunk&lt;1,NS_SPRJ::MENU_TITLEFLOW_SAVEDATA&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xEB0)]
    public nint SimpleDataChunk_1_MENU_TITLEFLOW_SAVEDATA;

    /// <summary>vtable of an embedded NS_SPRJ::CSMenuSystemSaveLoad::SimpleDataChunk&lt;3,NS_SPRJ::DETAIL_STATUS_VIEW_STATE_SAVEDATA&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xED8)]
    public nint SimpleDataChunk_3_DETAIL_STATUS_VIEW_STATE_SAVEDATA;

    [FieldOffset(0xF68)]
    public ulong Unk_F68;
}
