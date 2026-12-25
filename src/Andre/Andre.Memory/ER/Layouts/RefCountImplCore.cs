using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>Scaleform::RefCountImplCore. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("Scaleform::RefCountImplCore", Vtable = 0x2BA9F38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct RefCountImplCore
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: is an index into a table; address passed as r8 to 11878A0; address passed as rcx to 1144110.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;
}
