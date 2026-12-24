using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAdhocTextScreenDrawEntity</summary>
[GameClass("CS::CSAdhocTextScreenDrawEntity", Vtable = 0x2B82778, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSAdhocTextScreenDrawEntity
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
