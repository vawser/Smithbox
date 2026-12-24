using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSVoiceChatManager</summary>
[GameClass("CS::CSVoiceChatManager", Vtable = 0x2CA29F0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSVoiceChatManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x9)] public byte Unk_9;
    [FieldOffset(0xA)] public byte Unk_A;
}
