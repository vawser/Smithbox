using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::SprjChrMaterialModule points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjChrMaterialModule+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F98)]
public unsafe struct SprjChrMaterialModule_8
{
    [FieldOffset(0x1F90)]
    public SprjChrMaterialModule_8_1F90* Unk_1F90;
}
