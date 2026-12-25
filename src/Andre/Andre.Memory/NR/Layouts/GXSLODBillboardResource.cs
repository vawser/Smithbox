using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSLODBillboardResource. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODBillboardResource")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct GXSLODBillboardResource
{
    [FieldOffset(0x10)]
    [Source("1E5E310 sets it at the end and does nothing when it is already set")]
    public bool IsReady;

    [FieldOffset(0x18)]
    [Source("1E5E310 stores it; 1E5E260 frees with it")]
    public nint Allocator;

    [FieldOffset(0x150)]
    public GXSLODBillboardTexture* GXSLODBillboardTexture;
}
