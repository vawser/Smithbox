using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSSgEzDraw. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSSgEzDraw")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSSgEzDraw
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSSgEzDraw.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: returned by 1519C80; passed as xmm0 to 293CF80; copied to another object.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;
}
