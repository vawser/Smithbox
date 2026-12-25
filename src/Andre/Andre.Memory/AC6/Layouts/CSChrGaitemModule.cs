using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrGaitemModule. Items the character uses, and their cooldowns</summary>
[GameClass("CS::CSChrGaitemModule", Vtable = 0x3805B58, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSChrGaitemModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Allocator of the map of item cooldowns.</summary>
    [FieldOffset(0x10)]
    [Source("825FE0 gives the address to 825170, which adds an entry to the map")]
    public nint CooldownsAllocator;

    /// <summary>Head node of the map of cooldowns, whose key is the EquipParamGoods ID. The head itself holds no item.</summary>
    [FieldOffset(0x18)]
    [Source("825B40, 825FE0 and update 8262E0 look items up from its tree")]
    public CSItemCooldown* CooldownsHead;

    /// <summary>EquipParamGoods ID of the item being used; -1 is none.</summary>
    [FieldOffset(0x28)]
    [Source("825FE0 stores the result of 826B50 looked up with 159D6F0; 826210 sets it to -1")]
    public int UsedGoodsId;

    /// <summary>The EquipParamGoods row of the item being used.</summary>
    [FieldOffset(0x30)]
    [Source("825FE0 stores the row that 159D6F0 found and reads the cooldown from it; 826210 clears it")]
    public nint UsedGoodsRow;
}
