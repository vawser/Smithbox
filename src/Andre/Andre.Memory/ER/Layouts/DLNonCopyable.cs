using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLUT::DLNonCopyable</summary>
[GameClass("DLUT::DLNonCopyable", Vtable = 0x29CD680, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct DLNonCopyable
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public CSScaleformValue ScaleformValue;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xF8)] public byte Unk_F8;
    [FieldOffset(0x100)] public ulong Unk_100;
}
