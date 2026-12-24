using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXWaterInteractionManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXWaterInteractionManager", Vtable = 0x2F11198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct GXWaterInteractionManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public ulong Unk_68;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x88)] public nint DLPlainLightMutex;
    [FieldOffset(0xD4)] public byte Unk_D4;
    [FieldOffset(0xE0)] public float Unk_E0;
    [FieldOffset(0xE8)] public ulong Unk_E8;
}
