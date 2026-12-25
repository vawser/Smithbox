using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrProxyListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrProxyListener", Vtable = 0x2C9E768)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x53)]
public unsafe struct CSChrProxyListener
{
    [FieldOffset(0x0)]
    public hknpCharacterProxyListener Base;

    /// <summary>Character the proxy belongs to.</summary>
    [FieldOffset(0x18)]
    [Source("constructor D97F30 stores its argument; D98140 hands it the touched characters")]
    public ChrIns* Owner;

    /// <summary>First node of the list of touched objects: the object and the next node.</summary>
    [FieldOffset(0x20)]
    [Source("D98460 adds a 16-byte node for each touched object, D98140 goes through them and frees them")]
    public nint FirstTouched;

    /// <summary>Last node of the list of touched objects.</summary>
    [FieldOffset(0x28)]
    [Source("D98460 hangs the new node behind it")]
    public nint LastTouched;

    /// <summary>Not named yet. Seen: passed as rcx to 629942; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Direction of the added plane.</summary>
    [FieldOffset(0x40)]
    [Source("D985D0 adds a plane with it to the proxy's contacts while HasExtraPlane is set")]
    public Vector4 ExtraPlaneNormal;

    /// <summary>An extra plane keeps the character from moving against ExtraPlaneNormal.</summary>
    [FieldOffset(0x51)]
    [Source("D985D0 adds the plane only while it is set; D98140 clears it")]
    public bool HasExtraPlane;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x52)]
    public byte Unk_52;
}
