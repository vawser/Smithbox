using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBulletTargetingSystemOwner. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBulletTargetingSystemOwner", Vtable = 0x2C07B80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSBulletTargetingSystemOwner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
