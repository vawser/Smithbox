using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMenuMarkersSaveData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMenuMarkersSaveData", Vtable = 0x2AC7200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSMenuMarkersSaveData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
