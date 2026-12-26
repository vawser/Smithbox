using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>Scaleform::RefCountImplCore. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("Scaleform::RefCountImplCore", Vtable = 0x2B900D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct RefCountImplCore
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: copied to Scaleform::RefCountImplCore+0; bits 3FFFFFh tested; is an index into a table.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;
}
