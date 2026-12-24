using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXEnvCbManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXEnvCbManager", Vtable = 0x2F26258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct GXEnvCbManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xF0)] public ulong Unk_F0;
}
