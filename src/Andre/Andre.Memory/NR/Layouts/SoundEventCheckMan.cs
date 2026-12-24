using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SoundEventCheckManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::SoundEventCheckManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct SoundEventCheckMan
{
    [FieldOffset(0x9)] public byte Unk_9;
    [FieldOffset(0xA)] public byte Unk_A;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
}
