using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrFatalDamageDodgeModule. Dodges that save the character from damage that would kill it</summary>
[GameClass("CS::CSChrFatalDamageDodgeModule", Vtable = 0x2C12148, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSChrFatalDamageDodgeModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Dodges left.</summary>
    [FieldOffset(0x10)]
    [Source("function 443080 takes one off; 4432C0 is SetupDodgeRemainNum_OnInit in its debug text")]
    public byte DodgeRemainNum;
}
