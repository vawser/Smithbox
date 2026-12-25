using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSScaleformLoader</summary>
[GameClass("CS::CSScaleformLoader", Vtable = 0x3B09900, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSScaleformLoader
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 1A88BB0 sets up or destroys Scaleform::RefCountImplCore; tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of 1A79DB0 sets up or destroys Scaleform::RefCountImplCore; passed as rdx to 1A88BB0 sets up or destroys Scaleform::RefCountImplCore.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to the result of 15F4E80 sets up or destroys CS::CSScaleformLog; passed as rcx to 799355; passed as rdx to 1A7C470.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;
}
