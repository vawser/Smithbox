using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEnemyDamageModule</summary>
[GameClass("CS::CSEnemyDamageModule", Vtable = 0x2A3C0D8, Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct CSEnemyDamageModule
{
    [FieldOffset(0x0)]
    public CSChrDamageModule Base;

    /// <summary>Handle of the character that shares this one's damage; -1 is none.</summary>
    [FieldOffset(0xC0)]
    [Source("virtual 90 (44C010) stores it and warns when it is the character itself; 4413B0 passes periodic damage on to that character")]
    public ulong LinkedDamageHandle;
}
