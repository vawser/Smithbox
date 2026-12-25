using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkBehFootIkSceneModifier. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehFootIkSceneModifier", Vtable = 0x2B8B1F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSHkBehFootIkSceneModifier
{
    [FieldOffset(0x0)]
    public hkbSceneModifier Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 18; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
