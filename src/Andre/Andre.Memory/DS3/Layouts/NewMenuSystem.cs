using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>AppMenu::NewMenuSystem</summary>
[GameClass("AppMenu::NewMenuSystem", Vtable = 0x28E6520, Size = 0x3098)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3098)]
public unsafe struct NewMenuSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x3078)]
    public ArrayMenuWindowJob* ArrayMenuWindowJob;
}
