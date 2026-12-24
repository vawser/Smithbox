using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEzWork</summary>
[GameClass("CS::CSEzWork", Vtable = 0x2C00F48, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSEzWork
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;

    /// <summary>vtable of an embedded DLKR::DLPlainAdaptiveMutex&lt;-1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x20)] public nint DLPlainAdaptiveMutex_1;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;

    /// <summary>vtable of an embedded DLKR::DLPlainAdaptiveMutex&lt;-1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x70)] public nint DLPlainAdaptiveMutex_1_70;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::CSEzWork&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA8)] public nint EzUpdateTask_CSEzRabbitTask_CSEzWork;
    [FieldOffset(0xC8)] public CSEzWork* Unk_C8;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xE8)] public ulong Unk_E8;
}
