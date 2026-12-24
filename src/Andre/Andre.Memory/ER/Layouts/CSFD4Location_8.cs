using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSFD4LocationImp points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSFD4LocationImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSFD4Location_8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public CSFD4Location_9F0* Unk_8;

    [FieldOffset(0x10)]
    public CSFD4Location_9F0* Unk_10;

    [FieldOffset(0x18)]
    public CSFD4Location_9F0* Unk_18;
}
