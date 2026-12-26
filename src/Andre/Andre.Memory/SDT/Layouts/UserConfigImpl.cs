using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::UserConfigImpl. Meant for settings from a user file. In this game its getters, such as 119DFF0, only hand back the default they are given.</summary>
[GameClass("NS_SPRJ::UserConfigImpl", Vtable = 0x2BCC1B8, Size = 0x28)]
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
    [Source("constructor 119DDB0 stores the allocator from its settings")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 3E3E80.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 3E3E80.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
