using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSNetManImp points to at 0xB8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSNetManImp+B8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x188)]
public unsafe struct CSNetMan_B8
{
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x180)] public byte Unk_180;
    [FieldOffset(0x181)] public byte Unk_181;
    [FieldOffset(0x182)] public byte Unk_182;
    [FieldOffset(0x183)] public byte Unk_183;
    [FieldOffset(0x184)] public float Unk_184;
}
