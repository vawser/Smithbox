using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBulletState. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBulletState", Vtable = 0x2A2A428)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSBulletState
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
}
