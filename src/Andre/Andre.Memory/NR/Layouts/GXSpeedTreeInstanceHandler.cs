using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSPT::GXSpeedTreeInstanceHandler. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSPT::GXSpeedTreeInstanceHandler")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXSpeedTreeInstanceHandler
{
    /// <summary>The renderer the handler belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("1FBEF30 stores the SpeedTree renderer that makes this handler")]
    public GXSpeedTreeRenderer* Renderer;

    [FieldOffset(0x18)]
    [Source("1FBEF30 stores the address of the renderer's five ConstantBuffers; 1FC1FE0 picks one of them")]
    public nint InstanceConstantBuffers;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x49)]
    public byte Unk_49;

    /// <summary>Not named yet. Seen: mulps a calculation with GXSPT::GXSpeedTreeInstanceHandler+5C.</summary>
    [FieldOffset(0x4C)]
    public Vector4 Unk_4C;

    /// <summary>Not named yet. Seen: used in shufps with GXSPT::GXSpeedTreeInstanceHandler+5C; shufps GXSPT::GXSpeedTreeInstanceHandler+5C.</summary>
    [FieldOffset(0x5C)]
    public float Unk_5C;
}
