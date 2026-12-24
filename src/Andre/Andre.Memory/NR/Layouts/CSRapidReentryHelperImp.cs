using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRapidReentryHelperImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSRapidReentryHelperImp", Vtable = 0x2BF59A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSRapidReentryHelperImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public byte Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
}
