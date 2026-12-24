using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjGuiManagerImp points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjGuiManagerImp+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct SprjGuiManager_18
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB1)] public byte Unk_B1;
    [FieldOffset(0xB4)] public uint Unk_B4;
}
