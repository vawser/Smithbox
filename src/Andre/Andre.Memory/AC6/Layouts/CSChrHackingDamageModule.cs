using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrHackingDamageModule</summary>
[GameClass("CS::CSChrHackingDamageModule", Vtable = 0x381C2F8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSChrHackingDamageModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;
}
