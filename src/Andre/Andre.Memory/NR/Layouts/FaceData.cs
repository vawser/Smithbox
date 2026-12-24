using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FaceData</summary>
[GameClass("CS::FaceData", Vtable = 0x2BE6998, Size = 0x168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct FaceData
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x150)] public byte Unk_150;
}
