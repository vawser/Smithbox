using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXVisbTestSystem</summary>
[GameClass("GXSG::GXVisbTestSystem", Vtable = 0x2F1A408, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct GXVisbTestSystem
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public GXVisbTestQueryHandleManager GXVisbTestQueryHandleManager;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
}
