using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::FrpgRagdollIns points to at 0x2E8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::FrpgRagdollIns+2E8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FrpgRagdollIns_2E8
{
    /// <summary>Not named yet. Seen: shufps a calculation with NS_SPRJ::FrpgRagdollIns+2E8+0.</summary>
    [FieldOffset(0x0)]
    public Vector4 Unk_0;

    /// <summary>Not named yet. Seen: shufps a calculation with NS_SPRJ::FrpgRagdollIns+2E8+10.</summary>
    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    /// <summary>Not named yet. Seen: shufps a calculation with NS_SPRJ::FrpgRagdollIns+2E8+20.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;
}
