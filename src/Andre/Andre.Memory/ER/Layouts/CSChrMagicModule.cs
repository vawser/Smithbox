using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrMagicModule. Its size isn't known: the struct ends at the last field found. Spell the character is casting</summary>
[GameClass("CS::CSChrMagicModule", Vtable = 0x2A3D5C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct CSChrMagicModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Magic row of the current spell.</summary>
    [FieldOffset(0x10)]
    [Source("getter 453AB0; 453AD0 looks the Magic row up with it")]
    public int MagicId;
}
