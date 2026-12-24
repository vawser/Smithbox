using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FeSystemAnnounceViewModel</summary>
[GameClass("CS::FeSystemAnnounceViewModel", Vtable = 0x2AD2168, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FeSystemAnnounceViewModel
{
    [FieldOffset(0x0)] public MenuViewModel Base;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x38)] public ulong Unk_38;
}
