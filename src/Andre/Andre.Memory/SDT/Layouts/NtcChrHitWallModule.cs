using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::NtcChrHitWallModule. Finds the edges of walkable ground near the player</summary>
[GameClass("NS_SPRJ::NtcChrHitWallModule", Vtable = 0x2A83928, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct NtcChrHitWallModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to BA2100.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: used in sub with NS_SPRJ::NtcChrHitWallModule+90; tested for 0; set to 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Not named yet. Seen: sub NS_SPRJ::NtcChrHitWallModule+80; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Debug: how much of the edges is drawn.</summary>
    [FieldOffset(0x98)]
    [Source("debug text \"NaviMesh EndEdge Display Length\" (BA01A0)")]
    public float NavmeshEdgeShowLength;

    /// <summary>Debug: draws what was found.</summary>
    [FieldOffset(0x9D)]
    [Source("debug text \"Debug Draw\" (BA01A0)")]
    public bool DrawsDebug;
}
