using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrMaterialModule. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrMaterialModule", Vtable = 0x2A3DAC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct CSChrMaterialModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x1B)] [Source("state machine 328 ネットか")] public byte IsNet;
}
