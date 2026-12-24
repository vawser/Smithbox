using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSGraphicsImp points to at 0x98. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSGraphicsImp+98")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSGraphicsImp_98
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x90)] public ulong Unk_90;
}
