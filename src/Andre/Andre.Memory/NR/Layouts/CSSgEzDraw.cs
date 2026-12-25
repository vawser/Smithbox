using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSgEzDraw</summary>
[GameClass("CS::CSSgEzDraw", Vtable = 0x2C97018, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSSgEzDraw
{
    [FieldOffset(0x0)]
    public GXSgEntity Base;

    /// <summary>vtable of an embedded GXBS::GXDrawItem, whose own fields aren't traced</summary>
    [FieldOffset(0x80)]
    public nint GXDrawItem;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); points to an object: reads its +20 (UInt32); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;
}
