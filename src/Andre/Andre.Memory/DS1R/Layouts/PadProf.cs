using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::PadProf</summary>
[GameClass("NS_FRPG::PadProf", Vtable = 0x12DE5B8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct PadProf
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Points to a DLUI::DLUserInputMapperSet&lt;DLKR::DLMultiThreadingPolicy&gt;</summary>
    [FieldOffset(0x8)]
    public nint DLUserInputMapperSet_DLMultiThreadingPolicy;

    /// <summary>Points to a DLUID::DLUserInputMapperImpl&lt;DLKR::DLMultiThreadingPolicy&gt;</summary>
    [FieldOffset(0x10)]
    public nint DLUserInputMapperImpl_DLMultiThreadingPolicy;

    [FieldOffset(0x18)]
    public DLUserInputTraitsImpl_DLMultiThreadingPolicy* DLUserInputTraitsImpl_DLMultiThreadingPolicy;
}
