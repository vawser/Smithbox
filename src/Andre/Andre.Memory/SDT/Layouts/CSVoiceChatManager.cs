using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSVoiceChatManager</summary>
[GameClass("NS_SPRJ::CSVoiceChatManager", Vtable = 0x2B864C8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSVoiceChatManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x9)]
    public byte Unk_9;

    [FieldOffset(0xA)]
    public byte Unk_A;
}
