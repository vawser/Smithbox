using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::SprjGuiManagerImp points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjGuiManagerImp+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB2)]
public unsafe struct SprjGuiManager_18
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB1)] public byte Unk_B1;
}
