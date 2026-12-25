using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXSceneBokehFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXSceneBokehFilter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct GXSceneBokehFilter
{
    /// <summary>Not named yet. Seen: set to a pointer to GXBS::GXRenderTarget2D+0; compared with the result of 1C45FE0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;
}
