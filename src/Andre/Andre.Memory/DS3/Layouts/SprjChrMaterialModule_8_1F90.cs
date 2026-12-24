using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::SprjChrMaterialModule+8 points to at 0x1F90. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjChrMaterialModule+8+1F90")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct SprjChrMaterialModule_8_1F90
{
    [FieldOffset(0x68)]
    public SprjChrMaterialModule_8_1F90_68* Unk_68;
}
