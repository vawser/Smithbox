using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x7628. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldAiManagerImp+7628")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct CSWorldAiManager_7628
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public DLNonCopyable DLNonCopyable;
}
