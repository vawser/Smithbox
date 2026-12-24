using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODBillboardTexParamUpdater</summary>
[GameClass("GXSR::GXSLODBillboardTexParamUpdater", Vtable = 0x3266330, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct GXSLODBillboardTexParamUpdater
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public byte Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x30)] public nint Unk_30;
    [FieldOffset(0x38)] public nint Unk_38;
    [FieldOffset(0x40)] public nint Unk_40;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
}
