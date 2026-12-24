using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldSoundManImp points to at 0x5C30. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldSoundManImp+5C30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x359)]
public unsafe struct WorldSoundMan_5C30
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x88)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x358)] public byte Unk_358;
}
