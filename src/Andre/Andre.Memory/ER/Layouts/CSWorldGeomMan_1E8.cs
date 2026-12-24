using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldGeomManImp points to at 0x1E8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomManImp+1E8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9D)]
public unsafe struct CSWorldGeomMan_1E8
{
    [FieldOffset(0x0)] public byte Unk_0;
    [FieldOffset(0x1)] public byte Unk_1;
    [FieldOffset(0x2)] public byte Unk_2;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x48)] public byte Unk_48;
    [FieldOffset(0x49)] public byte Unk_49;
    [FieldOffset(0x50)] public float Unk_50;
    [FieldOffset(0x54)] public float Unk_54;
    [FieldOffset(0x64)] public float Unk_64;
    [FieldOffset(0x68)] public float Unk_68;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x9C)] public byte Unk_9C;
}
