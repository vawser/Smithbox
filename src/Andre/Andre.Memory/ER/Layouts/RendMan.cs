using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::RendManImp</summary>
[GameClass("CS::RendManImp", Vtable = 0x2BA44E8, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct RendMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public RendMan_8* Unk_8;
    [FieldOffset(0x10)] public StageRend* StageRend;
    [FieldOffset(0x18)] public GXSgLayerFlat* GXSgLayerFlat;
    [FieldOffset(0x20)] public CSSgEzDraw* SgEzDraw;
    [FieldOffset(0x28)] public CSEzDraw* EzDraw;
    [FieldOffset(0x30)] public CSEzDraw* EzDraw_30;
    [FieldOffset(0x38)] public CSEzDraw* EzDraw_38;
    [FieldOffset(0x40)] public CSEzDraw* EzDraw_40;
    [FieldOffset(0x48)] public CSEzDraw* EzDraw_48;
    [FieldOffset(0x50)] public CSEzDraw* EzDraw_50;
    [FieldOffset(0x58)] public CSEzDraw* EzDraw_58;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public CSEzDraw* EzDraw_80;
    [FieldOffset(0x88)] public RendMan_88* Unk_88;
    [FieldOffset(0x90)] public byte Unk_90;
    [FieldOffset(0x94)] public float Unk_94;
    [FieldOffset(0xD8)] public byte Unk_D8;
}
