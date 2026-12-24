using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4::FD4PadManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4PadManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x144)]
public unsafe struct FD4PadManager
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public byte Unk_10;
    [FieldOffset(0x18)] public FD4PadManager_18* Unk_18;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0xD8)] public FD4PadManager_D8* Unk_D8;
    [FieldOffset(0x130)] public byte Unk_130;
    [FieldOffset(0x140)] public float Unk_140;
}
