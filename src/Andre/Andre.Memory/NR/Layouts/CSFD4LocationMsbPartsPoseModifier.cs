using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationMsbPartsPoseModifier</summary>
[GameClass("CS::CSFD4LocationMsbPartsPoseModifier", Vtable = 0x2C90BC0, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSFD4LocationMsbPartsPoseModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); points to an object: reads its +0 (UInt32); points to an object: reads its +0 (Int32).</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: set to a new object of 60h bytes; points to an object: reads its +1C (UInt32); points to an object: reads its +20 (UInt64).</summary>
    [FieldOffset(0x70)]
    public nint Unk_70;
}
