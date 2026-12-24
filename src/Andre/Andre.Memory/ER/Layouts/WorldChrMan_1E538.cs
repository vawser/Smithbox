using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E538. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldChrManImp+1E538")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct WorldChrMan_1E538
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xE8)] public ulong Unk_E8;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0x100)] public ulong Unk_100;
}
