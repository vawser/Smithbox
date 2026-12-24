using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::RendManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::RendManImp", Vtable = 0x2CA4C48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct RendMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public StageRend* StageRend;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public byte Unk_90;
    [FieldOffset(0xD8)] public byte Unk_D8;
    [FieldOffset(0xE0)] public RendMan_E0* Unk_E0;
    [FieldOffset(0xE8)] public RendMan_E8* Unk_E8;
}
