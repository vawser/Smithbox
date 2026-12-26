using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldAiManagerImp points to at 0x1FE8. It has no vtable, so the game doesn't tell its name. Attack times that characters of the same kind share.</summary>
[GameClass("NS_SPRJ::SprjWorldAiManagerImp+1FE8", Size = 0xA18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA18)]
public unsafe struct SharedAttackTimes
{
    /// <summary>Entries in use, at most 128. Nothing in this game adds any.</summary>
    [FieldOffset(0x0)]
    [Source("5A0D40 searches this many entries")]
    public int Count;

    /// <summary>First of the 128 entries.</summary>
    [FieldOffset(0x4)]
    [Source("5A0D40 searches entries of 0x14 bytes from here")]
    public SharedAttackTime FirstEntry;
}
