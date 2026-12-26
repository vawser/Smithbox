using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::DamageDirIndicatorImp. Shows the direction that damage came from</summary>
[GameClass("NS_SPRJ::DamageDirIndicatorImp", Vtable = 0x29EF850, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DamageDirIndicator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First marker of a linked list; each holds the next one, a direction at +8, its strength at +14 and the time left at +18</summary>
    [FieldOffset(0x8)]
    [Source("8B2C90 links a new one in front for each hit; 8B2F30 lets each fade and frees it")]
    public nint FirstIndicator;
}
