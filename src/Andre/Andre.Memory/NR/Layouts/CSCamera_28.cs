using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSCameraImp points to at 0x28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSCameraImp+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSCamera_28
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x60)] public ulong Unk_60;
}
