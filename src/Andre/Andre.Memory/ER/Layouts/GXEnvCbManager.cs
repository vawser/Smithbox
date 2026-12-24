using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXEnvCbManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXEnvCbManager", Vtable = 0x2F26258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct GXEnvCbManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] [Source("buffers owned by the manager, freed with it")] public fixed ulong Buffers[16];
    [FieldOffset(0xC8)] [Source("constant data is written through it")] public nint UploadBuffer;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE8)] [Source("constructor argument")] public GXEnvironmentManager* EnvironmentManager;
    [FieldOffset(0xF0)] [Source("constructor argument")] public nint Allocator;
}
