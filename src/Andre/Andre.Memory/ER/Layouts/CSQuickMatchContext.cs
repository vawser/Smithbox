using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSQuickMatchContext. Its size isn't known: the struct ends at the last field found. Answers for the rules of a quick match, the base of the colosseum context</summary>
[GameClass("CS::CSQuickMatchContext", Vtable = 0x2B44C88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct CSQuickMatchContext
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Kind of the match</summary>
    [FieldOffset(0x8)]
    [Source("constructor A3D640 stores its argument; A3E0B0 and A3E0A0 sort the types into groups")]
    public int MatchType;
}
