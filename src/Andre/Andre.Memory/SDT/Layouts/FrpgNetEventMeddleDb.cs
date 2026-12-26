using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetEventMeddleDb. Events that other players trigger in this world; a leftover</summary>
[GameClass("NS_SPRJ::FrpgNetEventMeddleDb", Vtable = 0x29B31F0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FrpgNetEventMeddleDb
{
    [FieldOffset(0x0)]
    public FrpgNetDb Base;

    [FieldOffset(0x20)]
    [Source("first member of the list 779210 adds to")]
    public nint EventsAllocator;

    /// <summary>List of the events received.</summary>
    [FieldOffset(0x28)]
    [Source("779210 adds what another player sent, update 7790A0 drops finished ones")]
    public nint EventsHead;

    [FieldOffset(0x30)]
    [Source("779210 raises it, update 7790A0 lowers it")]
    public long EventCount;
}
