using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXSgWorld</summary>
[GameClass("GXSG::GXSgWorld", Vtable = 0x2F1D6C0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GXSgWorld
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with GXSG::GXSgWorld+20; points to an object: reads its +0 (UInt64); passed as rcx to 1ADCAD0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with GXSG::GXSgWorld+18; passed as rdx to 1ADCAD0; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;
}
