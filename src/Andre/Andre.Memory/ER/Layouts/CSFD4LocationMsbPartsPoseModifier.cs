using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationMsbPartsPoseModifier</summary>
[GameClass("CS::CSFD4LocationMsbPartsPoseModifier", Vtable = 0x2B72B78, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSFD4LocationMsbPartsPoseModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt32); points to an object: reads its +0 (Int32).</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Points to a CS::CSFD4MdlMtx</summary>
    [FieldOffset(0x70)]
    public nint CSFD4MdlMtx;
}
