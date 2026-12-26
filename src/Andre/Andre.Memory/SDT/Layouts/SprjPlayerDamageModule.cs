using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjPlayerDamageModule. Damage module of players</summary>
[GameClass("NS_SPRJ::SprjPlayerDamageModule", Vtable = 0x2A7DA48, Size = 0x3D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D0)]
public unsafe struct SprjPlayerDamageModule
{
    [FieldOffset(0x0)]
    public SprjChrDamageModule Base;

    /// <summary>Not named yet. Seen: compared with FEh; passed as rdx to 842F10; passed as rdx to 842E70.</summary>
    [FieldOffset(0x170)]
    public byte Unk_170;

    /// <summary>Largest angle the player turns to an enemy it has hit, in degrees.</summary>
    [FieldOffset(0x3C0)]
    [Source("debug text \"ダメージを与えたときの旋回\" (B71270); B72810")]
    public float HitTurnMaxAngle;

    /// <summary>How long that turn takes, in seconds.</summary>
    [FieldOffset(0x3C4)]
    [Source("debug text \"ダメージを与えたときの旋回\" (B71270); B72810")]
    public float HitTurnTime;
}
