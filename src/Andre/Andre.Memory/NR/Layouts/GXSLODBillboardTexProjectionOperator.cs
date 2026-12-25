using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSLODBillboardTexProjectionOperator. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODBillboardTexProjectionOperator")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D0)]
public unsafe struct GXSLODBillboardTexProjectionOperator
{
    [FieldOffset(0x68)]
    [Source("allocator of the list freed by 1E61BC0")]
    public nint ViewportsAllocator;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x88)]
    [Source("allocator of the list freed by 1E61BC0")]
    public nint RotationsAllocator;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1D459B0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Billboard textures being made.</summary>
    [FieldOffset(0x160)]
    [Source("first argument of 1E620D0; 1E62110 reads it")]
    public GXSLODBillboardResource* TargetResource;

    /// <summary>Second set of billboard textures.</summary>
    [FieldOffset(0x168)]
    [Source("second argument of 1E620D0, called by 1D342E0 with BillboardResource1")]
    public GXSLODBillboardResource* SecondResource;

    /// <summary>Half the size of the model as seen in one capture.</summary>
    [FieldOffset(0x190)]
    [Source("1E625D0 takes the largest extent of the turned bounds and halves it")]
    public Vector2 HalfSize;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;
}
