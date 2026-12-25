using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::UserConfigImpl</summary>
[GameClass("CS::UserConfigImpl", Vtable = 0x2BFDCB8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct UserConfigImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Allocator of the object<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor E76D70 stores the allocator from its settings")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("first member of the map at 18")]
    public nint SettingsAllocator;

    /// <summary>Map from the name of a setting to its value.</summary>
    [FieldOffset(0x18)]
    [Source("E76D70 and E76E00 look settings up by name")]
    public nint Settings;

    [FieldOffset(0x20)]
    [Source("element count of the map at Settings")]
    public long SettingCount;
}
