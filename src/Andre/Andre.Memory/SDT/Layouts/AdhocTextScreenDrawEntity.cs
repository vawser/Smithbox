using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::AdhocTextScreenDrawEntity. Debug text at a place on the screen, with its scale and colour</summary>
[GameClass("NS_SPRJ::AdhocTextScreenDrawEntity", Vtable = 0x2B67A78, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct AdhocTextScreenDrawEntity
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 178690.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Position from the left</summary>
    [FieldOffset(0x38)]
    [Source("FB40B0 stores the first number; FB3A00 hands over the column")]
    public float X;

    /// <summary>Position from the top</summary>
    [FieldOffset(0x3C)]
    [Source("FB40B0 stores the second number; FB3A00 hands over the row")]
    public float Y;
}
