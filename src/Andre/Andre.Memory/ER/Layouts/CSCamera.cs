using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSCameraImp</summary>
[GameClass("CS::CSCameraImp", Vtable = 0x2A2D000, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSCamera
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSPersCam* PersCam;
    [FieldOffset(0x10)] public CSPersCam* PersCam_10;
    [FieldOffset(0x18)] public CSPersCam* PersCam_18;
    [FieldOffset(0x20)] public CSPersCam* PersCam_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
}
