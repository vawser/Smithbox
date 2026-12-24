using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkBehScriptRepositoryImp</summary>
[GameClass("CS::CSHkBehScriptRepositoryImp", Vtable = 0x2B8F850, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSHkBehScriptRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
