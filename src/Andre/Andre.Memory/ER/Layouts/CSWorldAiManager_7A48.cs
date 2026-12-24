using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x7A48. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldAiManagerImp+7A48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSWorldAiManager_7A48
{
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x70)] public nint Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xE0)] public nint Unk_E0;
}
