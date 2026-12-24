using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::EnemyCtrl points to at 0x180. It has no vtable, so the game doesn't tell its name. Turns the character towards a direction.</summary>
[GameClass("CS::EnemyCtrl+180")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct ChrTurnCtrl
{
    [FieldOffset(0x0)]
    [Source("3C3C60 stores the ChrCtrl")]
    public ChrCtrl* Owner;

    /// <summary>Turn speed (degrees per second).</summary>
    [FieldOffset(0x8)]
    [Source("3D16D0 sets it to NpcParam.turnVellocity (3C3F40); 720 when created")]
    public float TurnSpeed;
}
