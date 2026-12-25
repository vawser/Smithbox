using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkBehScriptRepositoryImp. Holds the loaded behaviour scripts</summary>
[GameClass("CS::CSHkBehScriptRepositoryImp", Vtable = 0x2C9B508, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSHkBehScriptRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded scripts by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor D5C920 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
