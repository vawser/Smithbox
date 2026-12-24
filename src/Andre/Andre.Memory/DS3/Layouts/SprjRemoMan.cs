using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjRemoMan</summary>
[GameClass("NS_SPRJ::SprjRemoMan", Vtable = 0x2940C08, Size = 0x1D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D0)]
public unsafe struct SprjRemoMan
{
    [FieldOffset(0x0)]
    public SprjStepLocal_SprjRemoMan Base;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Points to a NS_SPRJ::SprjRemoFactory</summary>
    [FieldOffset(0xE8)]
    public nint RemoFactory;

    [FieldOffset(0xF0)]
    public nint Unk_F0;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x154)]
    public uint Unk_154;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x188)]
    public ulong Unk_188;

    [FieldOffset(0x198)]
    public ulong Unk_198;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;
}
