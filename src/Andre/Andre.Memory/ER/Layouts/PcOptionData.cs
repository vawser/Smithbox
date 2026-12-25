using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::PcOptionData. Saved settings of the PC version</summary>
[GameClass("CS::PcOptionData", Vtable = 0x29EAD08, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct PcOptionData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or 5); and FDh.</summary>
    [FieldOffset(0xF)]
    public byte Unk_F;

    /// <summary>Keyboard and mouse bindings, 4 bytes each: the key code, then bits for keys held with it</summary>
    [FieldOffset(0x1A)]
    [Source("25D0C0 fills it with the letter keys W, S, D and A and others at the start; 25CB00 reads all A0h bytes from the save")]
    public fixed byte KeyBindings[160];
}
