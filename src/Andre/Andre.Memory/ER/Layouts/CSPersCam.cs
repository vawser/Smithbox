using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPersCam</summary>
[GameClass("CS::CSPersCam", Vtable = 0x2AA2B30, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSPersCam
{
    [FieldOffset(0x0)] public CSCam Base;
    [FieldOffset(0x50)] public float Unk_50;
    [FieldOffset(0x54)] public float Unk_54;
    [FieldOffset(0x58)] public float Unk_58;
    [FieldOffset(0x5C)] public float Unk_5C;
}
