using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRemoMan</summary>
[GameClass("CS::CSRemoMan", Vtable = 0x2B57FC8, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct CSRemoMan
{
    [FieldOffset(0x0)] public CSStepLocal_CSRemoMan Base;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;

    /// <summary>Points to a CS::CSRemoFactory</summary>
    [FieldOffset(0xD8)] public nint RemoFactory;
    [FieldOffset(0xE0)] public nint Unk_E0;
    [FieldOffset(0x148)] public uint Unk_148;
    [FieldOffset(0x14C)] public uint Unk_14C;
    [FieldOffset(0x160)] public ulong Unk_160;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x190)] public ulong Unk_190;
    [FieldOffset(0x198)] public ulong Unk_198;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;

    /// <summary>Points to a CS::CSRemoPreviewCtrl</summary>
    [FieldOffset(0x1C0)] public nint RemoPreviewCtrl;
    [FieldOffset(0x1D0)] public ulong Unk_1D0;
    [FieldOffset(0x1D8)] public nint Unk_1D8;
}
