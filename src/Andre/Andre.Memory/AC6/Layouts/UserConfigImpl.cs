using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::UserConfigImpl</summary>
[GameClass("CS::UserConfigImpl", Vtable = 0x3B701E0, Size = 0x28)]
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
    [Source("constructor 1746640 stores the allocator from its settings")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("first member of the map at 18")]
    public nint SettingsAllocator;

    /// <summary>Map from the name of a setting to its value.</summary>
    [FieldOffset(0x18)]
    [Source("1746EA0 and 1746FD0 look a setting up by its name, 170EBA9 reads Debug.Report.Funnel.OutputLocal from it; the destructor 1746730 clears it")]
    public nint Settings;

    /// <summary>Number of settings.</summary>
    [FieldOffset(0x20)]
    [Source("size of the map at Settings")]
    public long SettingCount;
}
