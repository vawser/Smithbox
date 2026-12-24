using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSVoiceChatManager</summary>
[GameClass("NS_SPRJ::CSVoiceChatManager", Vtable = 0x2974D30, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSVoiceChatManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ushort Unk_8;
    [FieldOffset(0xA)] public byte Unk_A;
}
