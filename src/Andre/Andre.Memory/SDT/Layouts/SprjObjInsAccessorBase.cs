using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjObjInsAccessorBase</summary>
[GameClass("NS_SPRJ::SprjObjInsAccessorBase", Vtable = 0x2960030, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjObjInsAccessorBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 603C50 virtual NS_SPRJ::SprjObjInsAccessorBase[100]; passed as rdx to 89A120; set to argument rdx.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;
}
