using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::RumbleManImp</summary>
[GameClass("NS_SPRJ::RumbleManImp", Vtable = 0x2828950, Size = 0x4230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4230)]
public unsafe struct RumbleMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x4010)] public uint Unk_4010;
    [FieldOffset(0x4218)] public ulong Unk_4218;
}
