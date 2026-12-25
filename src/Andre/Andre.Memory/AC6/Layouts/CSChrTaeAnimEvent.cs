using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrTaeAnimEvent. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrTaeAnimEvent")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSChrTaeAnimEvent
{
    /// <summary>Character that plays the animation</summary>
    [FieldOffset(0x10)]
    [Source("77C310 reads the character from it")]
    public ChrIns* Owner;
}
