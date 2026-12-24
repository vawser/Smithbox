using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>SprjHkBehManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SprjHkBehManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SprjHkBehManager
{
    [FieldOffset(0x8)] public SprjHkBehManager_8* Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public byte Unk_50;
    [FieldOffset(0x51)] public byte Unk_51;
    [FieldOffset(0x58)] public ulong Unk_58;
}
