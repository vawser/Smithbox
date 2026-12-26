using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMenuSystemSaveLoad::SimpleDataChunk&lt;3,NS_SPRJ::DETAIL_STATUS_VIEW_STATE_SAVEDATA&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSMenuSystemSaveLoad::SimpleDataChunk<3,NS_SPRJ::DETAIL_STATUS_VIEW_STATE_SAVEDATA>", Vtable = 0x29F2470)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SimpleDataChunk_3_DETAIL_STATUS_VIEW_STATE_SAVEDATA
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 8C01D0 virtual NS_SPRJ::CSMenuSystemSaveLoad::SimpleDataChunk&lt;3,NS_SPRJ::DETAIL_STATUS_VIEW_STATE_SAVEDATA&gt;[0]; copied to another object.</summary>
    [FieldOffset(0x8)]
    public Vector4 Unk_8;
}
