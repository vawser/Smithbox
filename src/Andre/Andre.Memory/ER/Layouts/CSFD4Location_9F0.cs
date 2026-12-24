using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSFD4LocationImp points to at 0x9F0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSFD4LocationImp+9F0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSFD4Location_9F0
{
    [FieldOffset(0x38)]
    public ulong Unk_38;
}
