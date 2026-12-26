using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrInsHandleTargetAccessor</summary>
[GameClass("NS_SPRJ::SprjChrInsHandleTargetAccessor", Vtable = 0x2962030, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjChrInsHandleTargetAccessor
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with -1; passed as rdx to A49F90; passed as rdx to A4A050.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +10 (UInt32); points to an object: reads its +20 (UInt8).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
