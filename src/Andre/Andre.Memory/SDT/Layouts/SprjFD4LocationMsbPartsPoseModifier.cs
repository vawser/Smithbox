using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4LocationMsbPartsPoseModifier</summary>
[GameClass("NS_SPRJ::SprjFD4LocationMsbPartsPoseModifier", Vtable = 0x2B50B30, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct SprjFD4LocationMsbPartsPoseModifier
{
    [FieldOffset(0x0)]
    public SprjFD4LocationModifier Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt32); points to an object: reads its +0 (Int32).</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public SprjFD4MdlMtx* MdlMtx;
}
