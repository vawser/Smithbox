using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrMagicModule. The spell in use</summary>
[GameClass("NS_SPRJ::SprjChrMagicModule", Vtable = 0x2A84F80, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjChrMagicModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Magic row of the selected spell; -1 none.</summary>
    [FieldOffset(0x10)]
    [Source("getter BA71E0; 9F5350 sets it")]
    public int MagicId;
}
