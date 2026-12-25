using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrFootEffectModule points to at 0x38. It has no vtable, so the game doesn't tell its name. Effect of one foot for turning while boosting</summary>
[GameClass("CS::CSChrFootEffectModule+38", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSTurnFootSfx
{
    /// <summary>Module this effect belongs to.</summary>
    [FieldOffset(0x0)]
    [Source("8936B0 takes the character and the feet from it")]
    public CSChrFootEffectModule* Module;

    /// <summary>Number of the foot in the list of feet.</summary>
    [FieldOffset(0x8)]
    [Source("8936B0 multiplies it with 150 and adds it to FootInfosBegin")]
    public int FootInfoIndex;

    /// <summary>The effect is on.</summary>
    [FieldOffset(0xC)]
    [Source("8936B0 sets it when it starts the effect and clears it when it stops it")]
    public bool IsPlaying;

    /// <summary>The effect itself; 0 is none.</summary>
    [FieldOffset(0x10)]
    [Source("8936B0 stores the effect that 1624B00 of CSSfxImp starts here with 6B75F0")]
    public CSFD4SingleSfxIns* Sfx;

    /// <summary>Ties the effect to Location.</summary>
    [FieldOffset(0x18)]
    [Source("inferred: constructor 88F840 makes an object of C0 bytes from Location with 12FF800; 8936B0 hands it to the effect once it is started")]
    public nint SfxPlacement;

    /// <summary>Place the effect follows.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 88F840 makes it with 12E3E20; 8936B0 writes the place of the foot into it with 1306190")]
    public CSFD4LocationMtx44Entity* Location;
}
