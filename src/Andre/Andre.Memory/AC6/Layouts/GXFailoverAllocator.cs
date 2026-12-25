using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXFailoverAllocator</summary>
[GameClass("GXBS::GXFailoverAllocator", Vtable = 0x3E3B3B0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct GXFailoverAllocator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to a pointer to GXSG::GXSgNumTreeRootNode+140; set to a pointer to global4F71B70+8C0; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to virtual 88 of GXBS::GXFailoverAllocator; passed as rcx to virtual 80 of GXBS::GXFailoverAllocator.</summary>
    [FieldOffset(0x10)]
    public GXFailoverAllocator* Unk_10;
}
