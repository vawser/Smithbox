using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::IGXShaderRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::IGXShaderRepository", Vtable = 0x2B73C80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct IGXShaderRepository
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
}
