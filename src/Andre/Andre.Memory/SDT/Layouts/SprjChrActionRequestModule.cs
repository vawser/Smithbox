using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrActionRequestModule</summary>
[GameClass("NS_SPRJ::SprjChrActionRequestModule", Vtable = 0x2A729D8, Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct SprjChrActionRequestModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
