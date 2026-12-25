using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::HeroOperationGuideViewModel</summary>
[GameClass("CS::HeroOperationGuideViewModel", Vtable = 0x2C48360, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct HeroOperationGuideViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x11)]
    public byte Unk_11;
}
