using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::TGXStructuredBuffer&lt;GXSR::GXRC_TB_WIND&gt;</summary>
[GameClass("GXBS::TGXStructuredBuffer<GXSR::GXRC_TB_WIND>", Vtable = 0x2F1B7D8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct TGXStructuredBuffer_GXRC_TB_WIND
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
