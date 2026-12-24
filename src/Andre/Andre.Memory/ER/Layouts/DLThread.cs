using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKR::DLThread</summary>
[GameClass("DLKR::DLThread", Vtable = 0x30B7E80, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct DLThread
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public uint Unk_10;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x28)] public nint DLPlainLightMutex;

    /// <summary>vtable of an embedded DLKR::DLPlainConditionSignal, whose own fields aren't traced</summary>
    [FieldOffset(0x58)] public nint DLPlainConditionSignal;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public byte Unk_B0;
}
