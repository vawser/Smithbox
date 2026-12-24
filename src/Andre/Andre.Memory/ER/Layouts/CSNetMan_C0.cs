using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSNetManImp points to at 0xC0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSNetManImp+C0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSNetMan_C0
{
    [FieldOffset(0x0)] public ulong Unk_0;
}
