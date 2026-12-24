using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSTaskImp points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSTaskImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSTaskImp_8
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public nint Unk_80;
    [FieldOffset(0xB0)] public nint Unk_B0;
}
