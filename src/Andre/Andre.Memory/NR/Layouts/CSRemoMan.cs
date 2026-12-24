using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRemoMan</summary>
[GameClass("CS::CSRemoMan", Vtable = 0x2C809D0, Size = 0x200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct CSRemoMan
{
    [FieldOffset(0x0)] public CSStepLocal_CSRemoMan Base;
    [FieldOffset(0x190)] public ulong Unk_190;
    [FieldOffset(0x198)] public ulong Unk_198;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;
    [FieldOffset(0x1C0)] public ulong Unk_1C0;
    [FieldOffset(0x1C8)] public ulong Unk_1C8;
    [FieldOffset(0x1E0)] public ulong Unk_1E0;

    /// <summary>Points to a CS::CSRemoPreviewCtrl</summary>
    [FieldOffset(0x1F0)] public nint RemoPreviewCtrl;
}
