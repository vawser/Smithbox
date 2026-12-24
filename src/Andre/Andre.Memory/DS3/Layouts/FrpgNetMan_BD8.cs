using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::FrpgNetManImp points to at 0xBD8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::FrpgNetManImp+BD8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x154)]
public unsafe struct FrpgNetMan_BD8
{
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x48)] public uint Unk_48;
    [FieldOffset(0x4C)] public uint Unk_4C;
    [FieldOffset(0x50)] public uint Unk_50;
    [FieldOffset(0x54)] public uint Unk_54;
    [FieldOffset(0x58)] public uint Unk_58;
    [FieldOffset(0x5C)] public uint Unk_5C;
    [FieldOffset(0x60)] public uint Unk_60;
    [FieldOffset(0x64)] public uint Unk_64;
    [FieldOffset(0x68)] public uint Unk_68;
    [FieldOffset(0x6C)] public uint Unk_6C;
    [FieldOffset(0x150)] public uint Unk_150;
}
