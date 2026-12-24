using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSScenarioPlacementManagerImp</summary>
[GameClass("CS::CSScenarioPlacementManagerImp", Vtable = 0x2CDD778, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSScenarioPlacementManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ushort Unk_20;
    [FieldOffset(0x22)] public byte Unk_22;
}
