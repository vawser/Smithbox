using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>SprjHkBehaviorStringId. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SprjHkBehaviorStringId")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjHkBehaviorStringId
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
