using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrShootModule points to at 0x140. It has no vtable, so the game doesn't tell its name. Aim of a weapon slot worked out ahead of the shot</summary>
[GameClass("CS::CSChrShootModule+140", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSSharedAim
{
    /// <summary>The aim is worked out for this update.</summary>
    [FieldOffset(0x4)]
    [Source("update 8EF590 clears it, then sets it when 6F69D0 has worked out the aim")]
    public bool IsValid;
}
