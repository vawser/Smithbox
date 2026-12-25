using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBulletTargetingSystemOwner</summary>
[GameClass("CS::CSBulletTargetingSystemOwner", Vtable = 0x2A2C570, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSBulletTargetingSystemOwner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +10 (Packed128_Float32); passed as rcx to 397C90; passed as rcx to 397C30.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: address passed as rdx to 508CD0 doc State Info (ER)/4. Entries (part 4).md:44 …    character manager (`140508CD0`).…; copied to another object; set to -1.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
