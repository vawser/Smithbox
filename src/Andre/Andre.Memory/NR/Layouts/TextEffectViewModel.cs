using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::TextEffectViewModel. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::TextEffectViewModel", Vtable = 0x2C47710)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1B8)]
public unsafe struct TextEffectViewModel
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x1B0)]
    public long Unk_1B0;
}
