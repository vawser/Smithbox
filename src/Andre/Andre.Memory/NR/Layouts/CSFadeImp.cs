using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFadeImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFadeImp", Vtable = 0x2C8ED70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSFadeImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Off means no fade is shown.</summary>
    [FieldOffset(0x58)]
    [Source("C792A0 returns no colour when it is 0; C79500 skips plates 7 and 8")]
    public bool IsEnabled;

    /// <summary>How strongly fade plate 8 blurs the picture; the last plate drives this blur instead of a colour.</summary>
    [FieldOffset(0x5C)]
    [Source("C79826 multiplies the strength of fade plate 8 by it and stores it in the scene's bokeh filter")]
    public float BokehScale;
}
