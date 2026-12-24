using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::DmgManImpl points to at 0x10. It has no vtable, so the game doesn't tell its name. One active attack hitbox</summary>
[GameClass("CS::DmgManImpl+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x388)]
public unsafe struct DmgAttack
{
    /// <summary>Number of the attack, kept by bullets and characters to find it</summary>
    [FieldOffset(0x0)]
    [Source("functions 539AC0 and 539920 find the attack with it; the upper half is its place in the pool")]
    public uint Handle;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Havok shape of the hitbox</summary>
    [FieldOffset(0x18)]
    [Source("function 5318D0 makes it, a capsule in 537010, and 531000 deletes it")]
    public nint Shape;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Handle of the character that attacks</summary>
    [FieldOffset(0x30)]
    [Source("function 537010 copies the handle of the attacking character, -1 when there is none")]
    public ulong OwnerHandle;

    [FieldOffset(0x280)]
    public ulong Unk_280;

    [FieldOffset(0x288)]
    public ulong Unk_288;

    /// <summary>What this attack has hit already</summary>
    [FieldOffset(0x2C8)]
    [Source("functions 537010 and 534410 share the record and count its users, 531000 gives it back")]
    public DmgHitRecord* HitRecord;

    /// <summary>A second record of what was hit, kept beside HitRecord</summary>
    [FieldOffset(0x2D0)]
    [Source("function 537010 shares it from the linked attack like HitRecord, 531000 gives it back")]
    public DmgHitRecord* SecondHitRecord;

    /// <summary>Priority record shared by attacks that belong together</summary>
    [FieldOffset(0x2D8)]
    [Source("function 534390 stores it and counts its users, 531000 gives it back with 52DBF0")]
    public nint PriorityRecord;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x2E8)]
    public nint DLNonCopyable;

    /// <summary>Next attack that belongs to the same parent</summary>
    [FieldOffset(0x320)]
    [Source("function 534390 walks the child attacks through it")]
    public DmgAttack* NextSibling;

    /// <summary>First of the attacks that belong to this one</summary>
    [FieldOffset(0x328)]
    [Source("function 534390 hands the priority record on to each attack in this list")]
    public DmgAttack* FirstChild;

    [FieldOffset(0x340)]
    public ulong Unk_340;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x348)]
    public nint DLNonCopyable_348;

    /// <summary>Next attack in the active list or the free list</summary>
    [FieldOffset(0x380)]
    [Source("functions 539B20 and 538470 walk both lists through it")]
    public DmgAttack* Next;
}
