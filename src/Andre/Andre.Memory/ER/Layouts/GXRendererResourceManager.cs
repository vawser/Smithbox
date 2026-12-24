using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXRendererResourceManager</summary>
[GameClass("GXSR::GXRendererResourceManager", Vtable = 0x3035BE0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXRendererResourceManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public nint Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
}
