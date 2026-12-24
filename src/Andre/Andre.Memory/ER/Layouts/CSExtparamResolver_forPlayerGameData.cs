using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSExtparamResolver_forPlayerGameData. Finds the parameters that come from the data of a player</summary>
[GameClass("CS::CSExtparamResolver_forPlayerGameData", Vtable = 0x2A7BC40, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSExtparamResolver_forPlayerGameData
{
    [FieldOffset(0x0)]
    public CSExtparamResolver Base;

    /// <summary>The player the parameters come from</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument")]
    public PlayerGameData* PlayerGameData;
}
