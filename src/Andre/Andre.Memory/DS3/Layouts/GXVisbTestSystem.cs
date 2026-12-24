using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSG::GXVisbTestSystem</summary>
[GameClass("GXSG::GXVisbTestSystem", Vtable = 0x3D49850, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXVisbTestSystem
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;

    /// <summary>vtable of an embedded GXSG::GXVisbTestQueryHandleManager, whose own fields aren't traced</summary>
    [FieldOffset(0x10)] public nint GXVisbTestQueryHandleManager;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public ulong Unk_68;
}
