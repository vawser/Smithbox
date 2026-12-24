using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventSoundCtrl</summary>
[GameClass("CS::CSEventSoundCtrl", Vtable = 0x2A7A550, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSEventSoundCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
}
