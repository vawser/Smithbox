using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::SprjChrMaterialModule+8+1F90 points to at 0x68. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjChrMaterialModule+8+1F90+68")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F4)]
public unsafe struct SprjChrMaterialModule_8_1F90_68
{
    [FieldOffset(0x1F0)]
    [Source("state machine 328 ネットか")]
    public uint IsNet;
}
