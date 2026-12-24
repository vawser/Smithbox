using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldSoundManImp points to at 0x5C28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldSoundManImp+5C28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A8)]
public unsafe struct WorldSoundMan_5C28
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public CSSoundRegionCheckList SoundRegionCheckList;
    [FieldOffset(0xA8)] public CSSoundRegionCheckList SoundRegionCheckList_A8;
    [FieldOffset(0x120)] public CSSoundRegionCheckList SoundRegionCheckList_120;
    [FieldOffset(0x198)] public CSSoundRegionCheckList SoundRegionCheckList_198;
    [FieldOffset(0x210)] public CSSoundRegionCheckList SoundRegionCheckList_210;
    [FieldOffset(0x288)] public CSSoundRegionCheckList SoundRegionCheckList_288;
    [FieldOffset(0x364)] public ushort Unk_364;
    [FieldOffset(0x366)] public ushort Unk_366;
    [FieldOffset(0x370)] public ulong Unk_370;
    [FieldOffset(0x380)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
