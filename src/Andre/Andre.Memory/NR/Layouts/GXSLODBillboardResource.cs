using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSLODBillboardResource. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODBillboardResource")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct GXSLODBillboardResource
{
    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Points to a GXSR::GXSLODBillboardTexture</summary>
    [FieldOffset(0x150)]
    public nint GXSLODBillboardTexture;
}
