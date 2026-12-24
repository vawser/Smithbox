using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::TGXStructuredBuffer&lt;GXSR::GXRC_TB_WIND&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::TGXStructuredBuffer<GXSR::GXRC_TB_WIND>")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct TGXStructuredBuffer_GXRC_TB_WIND
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
