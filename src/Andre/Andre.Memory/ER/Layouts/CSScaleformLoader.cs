using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSScaleformLoader</summary>
[GameClass("CS::CSScaleformLoader", Vtable = 0x2BC06F8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSScaleformLoader
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 11664E0 sets up or destroys Scaleform::RefCountImplCore.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of 113F1E0 sets up or destroys Scaleform::RefCountImplCore; passed as rdx to 11664E0 sets up or destroys Scaleform::RefCountImplCore.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
