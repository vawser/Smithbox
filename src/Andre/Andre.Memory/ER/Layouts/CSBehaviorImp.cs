using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBehaviorImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBehaviorImp", Vtable = 0x2B93020)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSBehaviorImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSBehCommonScript* BehCommonScript;

    [FieldOffset(0x10)]
    public CSHkBehCharaCreaterThread* HkBehCharaCreaterThread;
}
