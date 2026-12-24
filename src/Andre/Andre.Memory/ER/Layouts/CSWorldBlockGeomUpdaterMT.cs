using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldBlockGeomUpdaterMT</summary>
[GameClass("CS::CSWorldBlockGeomUpdaterMT", Vtable = 0x2A88E90, Size = 0x270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
public unsafe struct CSWorldBlockGeomUpdaterMT
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x218)] public ulong Unk_218;
    [FieldOffset(0x220)] public ulong Unk_220;
    [FieldOffset(0x260)] public ulong Unk_260;
    [FieldOffset(0x268)] public uint Unk_268;
}
