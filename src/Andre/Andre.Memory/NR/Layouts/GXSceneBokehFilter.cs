using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXSceneBokehFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXSceneBokehFilter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct GXSceneBokehFilter
{
    [FieldOffset(0x50)]
    public ulong Unk_50;
}
