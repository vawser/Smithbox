using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventMultiWallCtrl</summary>
[GameClass("NS_SPRJ::SprjEventMultiWallCtrl", Vtable = 0x2991EA8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjEventMultiWallCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: copied to another object; set to -1.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;
}
