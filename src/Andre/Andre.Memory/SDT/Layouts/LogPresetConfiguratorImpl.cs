using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::LogPresetConfiguratorImpl. Keeps named presets of the log settings</summary>
[GameClass("NS_SPRJ::LogPresetConfiguratorImpl", Vtable = 0x2BB94C0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct LogPresetConfiguratorImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the map</summary>
    [FieldOffset(0x10)]
    [Source("11540D0 makes the nodes with it")]
    public nint PresetsAllocator;

    /// <summary>Head node of the map of presets</summary>
    [FieldOffset(0x18)]
    [Source("11539D0 makes the head node; 11541F0 removes entries from it")]
    public nint PresetsHead;

    /// <summary>Number of presets</summary>
    [FieldOffset(0x20)]
    [Source("11541F0 sets it to 0 as the map is emptied")]
    public ulong PresetsCount;
}
