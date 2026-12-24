using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrGrassHitModule. Finds the grass the character walks through</summary>
[GameClass("CS::CSChrGrassHitModule", Vtable = 0x2C12250, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrGrassHitModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Kind of grass the character is in; 0 is none.</summary>
    [FieldOffset(0x10)]
    [Source("update 443F40 clears it and sets it again from the cast below the character")]
    public byte GrassHitType;

    /// <summary>GrassHitType of the frame before.</summary>
    [FieldOffset(0x11)]
    [Source("update 443F40 copies GrassHitType into it")]
    public byte PreviousGrassHitType;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint FD4Time;

    /// <summary>Time in seconds until the next check.</summary>
    [FieldOffset(0x20)]
    [Source("update 443F40 counts it down and casts at 0")]
    public float CheckTimer;

    /// <summary>Time in seconds between checks.</summary>
    [FieldOffset(0x28)]
    [Source("update 443F40 adds it to CheckTimer")]
    public float CheckInterval;

    /// <summary>Fixed GrassHitType for tests; -1 is none.</summary>
    [FieldOffset(0x38)]
    [Source("update 443F40 uses it instead of the cast unless it is negative")]
    public int GrassHitTypeOverride;
}
