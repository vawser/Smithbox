using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FaceData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::FaceData", Vtable = 0x29EA338)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x15C)]
public unsafe struct FaceData
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x128)] public nint Unk_128;
    [FieldOffset(0x154)] public byte Unk_154;
    [FieldOffset(0x158)] public uint Unk_158;
}
