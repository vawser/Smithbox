using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventFieldInsInfo. Characters and objects that a script picked out.</summary>
[GameClass("NS_SPRJ::SprjEventFieldInsInfo", Vtable = 0x2991DE8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjEventFieldInsInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("vector allocator")]
    public nint FilterAllocator;

    /// <summary>Array of int handles.</summary>
    [FieldOffset(0x10)]
    [Source("6D9DE0 (AI Lua AddFieldInsFilter) adds a handle")]
    public nint FilterBegin;

    [FieldOffset(0x18)]
    [Source("vector end")]
    public nint FilterEnd;

    [FieldOffset(0x20)]
    [Source("vector end of storage")]
    public nint FilterCapacityEnd;
}
