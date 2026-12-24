using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::DmgManImpl points to at 0x10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::DmgManImpl+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x420)]
public unsafe struct DmgMan_10
{
    [FieldOffset(0x0)] public uint Unk_0;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x280)] public ulong Unk_280;
    [FieldOffset(0x288)] public ulong Unk_288;
    [FieldOffset(0x2C8)] public ulong Unk_2C8;
    [FieldOffset(0x2D0)] public ulong Unk_2D0;
    [FieldOffset(0x2D8)] public ulong Unk_2D8;
    [FieldOffset(0x2E8)] public DLNonCopyable DLNonCopyable;
}
