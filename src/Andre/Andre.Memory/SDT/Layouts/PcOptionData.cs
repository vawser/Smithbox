using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PcOptionData. Saved settings of the PC version</summary>
[GameClass("NS_SPRJ::PcOptionData", Vtable = 0x29CBE48, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct PcOptionData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Keyboard and mouse bindings, 4 bytes each: the key code, then bits for keys held with it</summary>
    [FieldOffset(0x28)]
    [Source("7BE8B0 fills it with the letter keys W, S, D and A and others at the start; 7BE0A0 reads all A0h bytes from the save")]
    public fixed byte KeyBindings[160];
}
