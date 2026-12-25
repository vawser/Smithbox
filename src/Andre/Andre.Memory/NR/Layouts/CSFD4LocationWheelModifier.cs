using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationWheelModifier</summary>
[GameClass("CS::CSFD4LocationWheelModifier", Vtable = 0x2C90DD0, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSFD4LocationWheelModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    /// <summary>Not named yet. Seen: is an index into a table; compared with CS::CSFD4LocationWheelModifier+78; passed as rcx to 2695450.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: compared with CS::CSFD4LocationWheelModifier+70; passed as rdx to 2695450; sub CS::CSFD4LocationWheelModifier+70.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;
}
