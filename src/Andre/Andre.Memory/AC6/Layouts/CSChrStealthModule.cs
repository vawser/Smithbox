using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrStealthModule. Stealth of the character</summary>
[GameClass("CS::CSChrStealthModule", Vtable = 0x3812408, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrStealthModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Stealth is on.</summary>
    [FieldOffset(0x10)]
    [Source("862D60 stores the new state and plays an animation when it changes; 862E40 gives it the wanted state")]
    public bool IsStealthActive;
}
