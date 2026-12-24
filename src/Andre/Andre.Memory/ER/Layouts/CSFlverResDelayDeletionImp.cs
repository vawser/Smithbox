using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFlverResDelayDeletionImp</summary>
[GameClass("CS::CSFlverResDelayDeletionImp", Vtable = 0x2B74720, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSFlverResDelayDeletionImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x30)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_30;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)] public nint DLPlainLightMutex;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xE1)] public byte Unk_E1;
    [FieldOffset(0xE8)] public ulong Unk_E8;
}
