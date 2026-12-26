using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXFFX::GXFfxDebugDrawer. Debug: draws the names of running effects into the world.</summary>
[GameClass("GXFFX::GXFfxDebugDrawer", Vtable = 0x326A050, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXFfxDebugDrawer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 3F9BB0 stores its argument")]
    public nint Allocator;

    /// <summary>Whether anything is drawn</summary>
    [FieldOffset(0x10)]
    [Source("3EE030 sets it while the scene control's DrawEffectIds or DrawEffectBounds is on")]
    public bool IsActive;

    [FieldOffset(0x18)]
    [Source("constructor 3F9BB0 stores the allocator as the head of the vector at +20")]
    public nint EntriesAllocator;

    /// <summary>Effects to draw this frame.</summary>
    [FieldOffset(0x20)]
    [Source("F7ABC0 takes entries of 90h bytes from it and draws the names in them; 3FA010 empties it each frame")]
    public nint EntriesBegin;

    [FieldOffset(0x28)]
    [Source("end of the vector at +20 (3FA010)")]
    public nint EntriesEnd;

    [FieldOffset(0x30)]
    [Source("third pointer of the vector at +20, cleared by 3F9BB0")]
    public nint EntriesCapacityEnd;

    /// <summary>Lock of the entries to be drawn</summary>
    [FieldOffset(0x38)]
    [Source("F7ABC0 locks it while it goes over the entries")]
    public DLPlainSpinLock EntryLock;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 3FB630.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: set to the result of 3FB630; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 3FB630.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: set to the result of 3FB630; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 3FB630.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: set to the result of 3FB630; set to 0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Bits of what is drawn: 1 effect IDs, 2 bounding boxes</summary>
    [FieldOffset(0x138)]
    [Source("3EE030 sets value 1 from DrawEffectIds and value 2 from DrawEffectBounds")]
    public uint DrawFlags;
}
