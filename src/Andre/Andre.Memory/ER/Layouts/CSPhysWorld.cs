using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPhysWorld</summary>
[GameClass("CS::CSPhysWorld", Vtable = 0x2B98A68, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSPhysWorld
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x38)] public nint DLPlainLightMutex;
    [FieldOffset(0x68)] public ulong Unk_68;
}
