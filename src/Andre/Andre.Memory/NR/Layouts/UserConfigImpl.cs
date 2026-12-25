using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::UserConfigImpl</summary>
[GameClass("CS::UserConfigImpl", Vtable = 0x2CDA4D0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct UserConfigImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Allocator of the object<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor 72296D9 stores the allocator from its settings")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to FA48C5.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); address passed as rcx to 1A07FB5.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
