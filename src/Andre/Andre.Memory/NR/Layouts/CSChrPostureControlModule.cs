using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrPostureControlModule</summary>
[GameClass("CS::CSChrPostureControlModule", Vtable = 0x2C13BB0, Size = 0x270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
public unsafe struct CSChrPostureControlModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x268)]
    public ulong Unk_268;
}
