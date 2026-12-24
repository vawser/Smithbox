using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFileRepository</summary>
[GameClass("CS::CSFileRepository", Vtable = 0x29D69E0, Size = 0x258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct CSFileRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xE0)]
    public nint Unk_E0;

    /// <summary>Points to a DLCR2::RSResourceFileLoadEventQueue</summary>
    [FieldOffset(0x108)]
    public nint RSResourceFileLoadEventQueue;

    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;
}
