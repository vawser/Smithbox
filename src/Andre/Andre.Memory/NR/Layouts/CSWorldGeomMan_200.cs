using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldGeomManImp points to at 0x200. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomManImp+200")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSWorldGeomMan_200
{
    [FieldOffset(0x0)] public byte Unk_0;
    [FieldOffset(0x1)] public byte Unk_1;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
}
