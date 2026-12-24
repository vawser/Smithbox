using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRapidReentryHelperImp</summary>
[GameClass("CS::CSRapidReentryHelperImp", Vtable = 0x29FF8F8, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSRapidReentryHelperImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
}
