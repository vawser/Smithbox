using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>DLUI::DLUserInputTraits&lt;DLKR::DLMultiThreadingPolicy&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLUI::DLUserInputTraits<DLKR::DLMultiThreadingPolicy>", Vtable = 0x14D9C78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct DLUserInputTraits_DLMultiThreadingPolicy
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;
}
