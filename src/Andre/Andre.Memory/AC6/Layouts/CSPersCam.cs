using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPersCam. Its size isn't known: the struct ends at the last field found. A camera with a perspective lens. All cameras of the game build on it.</summary>
[GameClass("CS::CSPersCam")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSPersCam
{
    /// <summary>Not named yet. Seen: returned by 6BFA00; returned by 6BF9E0; returned by 6BF9A0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: bits 2f tested; address passed as rcx to 29235B0.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>Not named yet. Seen: copied to CS::StageRend+40+10; points to an object: reads its +50 (UInt8); points to an object: reads its +20 (UInt64).</summary>
    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    /// <summary>Not named yet. Seen: copied to CS::StageRend+40+20; passed as xmm1 to 2B22B0; passed as xmm1 to 292A3B0.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    /// <summary>Not named yet. Seen: copied to CS::StageRend+40+30; passed as xmm2 to 2B22B0; passed as xmm2 to 6BF4D0.</summary>
    [FieldOffset(0x30)]
    public Vector4 Unk_30;

    /// <summary>Not named yet. Seen: copied to CS::StageRend+40+40; returned by 6BFA30 virtual CS::ChrCam[38]; returned by 6BD670 virtual CS::ChrAimCam[30].</summary>
    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    /// <summary>Vertical field of view in radians.</summary>
    [FieldOffset(0x50)]
    [Source("constructor 128FB70 sets 0.7505 (43 degrees); 6E9630 blends it towards LockCamParam.camFovY in radians")]
    public BlendedFloat FieldOfView;

    /// <summary>Width divided by height.</summary>
    [FieldOffset(0x74)]
    [Source("constructor 128FB70 sets 16:9")]
    public BlendedFloat AspectRatio;

    /// <summary>Nothing closer than this is drawn, in metres.</summary>
    [FieldOffset(0x98)]
    [Source("constructor 128FB70 sets 0.1 and then 1")]
    public BlendedFloat NearClip;

    /// <summary>Nothing farther than this is drawn, in metres.</summary>
    [FieldOffset(0xBC)]
    [Source("constructor 128FB70 sets it to half a million")]
    public BlendedFloat FarClip;
}
