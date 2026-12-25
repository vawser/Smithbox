using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEnemyDamageModule</summary>
[GameClass("CS::CSEnemyDamageModule", Vtable = 0x2C11AF0, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSEnemyDamageModule
{
    [FieldOffset(0x0)]
    public CSChrDamageModule Base;

    [FieldOffset(0xC0)]
    public byte Unk_C0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xC1)]
    public byte Unk_C1;

    /// <summary>Handle of the character that shares this one's damage; -1 is none.</summary>
    [FieldOffset(0xD0)]
    [Source("virtual 90 (43FE90) stores it and warns when it is the character itself; 431B30 passes periodic damage on to that character")]
    public ulong LinkedDamageHandle;
}
