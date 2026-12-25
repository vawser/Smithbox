using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4LocationMtx44Entity</summary>
[GameClass("CS::CSFD4LocationMtx44Entity", Vtable = 0x3A78D00, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSFD4LocationMtx44Entity
{
    [FieldOffset(0x0)]
    public CSFD4LocationPose Base;

    /// <summary>Not named yet. Seen: copied to CS::CSRemoAnimAct+9F0; set to the result of 2A00C0; address passed as rdx to 2A00C0.</summary>
    [FieldOffset(0xA0)]
    public Vector4 Unk_A0;

    /// <summary>Not named yet. Seen: copied to CS::CSRemoAnimAct+A00; passed as xmm1 to 2A00C0; used in shufps with CS::CSFD4LocationMtx44Entity+A0.</summary>
    [FieldOffset(0xB0)]
    public Vector4 Unk_B0;

    /// <summary>Not named yet. Seen: copied to CS::CSRemoAnimAct+A10; returned by 12E4140 virtual CS::CSFD4LocationMtx44Entity[30]; passed as xmm2 to 2A00C0.</summary>
    [FieldOffset(0xC0)]
    public Vector4 Unk_C0;

    /// <summary>Not named yet. Seen: copied to CS::CSRemoAnimAct+A20; passed as xmm1 to 10F4D60; passed as xmm1 to 1108FB0.</summary>
    [FieldOffset(0xD0)]
    public Vector4 Unk_D0;
}
