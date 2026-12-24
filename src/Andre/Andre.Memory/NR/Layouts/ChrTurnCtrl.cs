using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::EnemyCtrl points to at 0x190. It has no vtable, so the game doesn't tell its name. Turns the character towards a direction.</summary>
[GameClass("CS::EnemyCtrl+190")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct ChrTurnCtrl
{
    [FieldOffset(0x0)]
    [Source("715B000 stores the ChrCtrl")]
    public ChrCtrl* Owner;

    /// <summary>Turn speed (degrees per second).</summary>
    [FieldOffset(0x8)]
    [Source("setter 398310, called when 3AB1F0 creates it; 720 when created (715B000)")]
    public float TurnSpeed;
}
