using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::PadProf</summary>
[GameClass("NS_FRPG::PadProf", Vtable = 0xD6BC40, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct PadProf
{
    [FieldOffset(0x0)]
    public uint Vtable;

    /// <summary>Points to a DLUI::DLUserInputMapperSet&lt;DLKR::DLMultiThreadingPolicy&gt;</summary>
    [FieldOffset(0x4)]
    public uint DLUserInputMapperSet_DLMultiThreadingPolicy;

    /// <summary>Points to a DLUID::DLUserInputMapperImpl&lt;DLKR::DLMultiThreadingPolicy&gt;</summary>
    [FieldOffset(0x8)]
    public uint DLUserInputMapperImpl_DLMultiThreadingPolicy;

    /// <summary>Points to a DLUID::DLUserInputTraitsImpl&lt;DLKR::DLMultiThreadingPolicy&gt;</summary>
    [FieldOffset(0xC)]
    public uint DLUserInputTraitsImpl_DLMultiThreadingPolicy;
}
