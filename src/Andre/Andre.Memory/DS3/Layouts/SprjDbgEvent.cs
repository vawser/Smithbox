using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>SprjDbgEvent. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SprjDbgEvent")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA9)]
public unsafe struct SprjDbgEvent
{
    [FieldOffset(0x1B)] public byte Unk_1B;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA8)] public byte Unk_A8;
}
