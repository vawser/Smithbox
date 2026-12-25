using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MultiPlayViewModel</summary>
[GameClass("CS::MultiPlayViewModel", Vtable = 0x2C48CE8, Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct MultiPlayViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>Multiplayer password as the menu shows it</summary>
    [FieldOffset(0x10)]
    [Source("menu text; 8E1D10 writes PlayerGameData MultiplayPassword or, if empty, menu message 1E082h")]
    public nint PasswordText;

    [FieldOffset(0x18)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;

    [FieldOffset(0x58)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_58;

    /// <summary>Name of the item paid to host other players</summary>
    [FieldOffset(0x90)]
    [Source("menu text; 8E1D10 ends with the item name 8BBC20 of the item in GameSystemCommonParam")]
    public nint HostItemName;

    [FieldOffset(0x98)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_98;
}
