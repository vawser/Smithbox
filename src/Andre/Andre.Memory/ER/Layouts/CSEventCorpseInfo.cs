using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventCorpseInfo</summary>
[GameClass("CS::CSEventCorpseInfo", Vtable = 0x2A76B18, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSEventCorpseInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 5B70A0; points to an object: reads its +8 (UInt32); passed as rcx to 5B70E0.</summary>
    [FieldOffset(0x8)]
    public nint Unk_8;
}
