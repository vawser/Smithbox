using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrJointModule</summary>
[GameClass("CS::CSChrJointModule", Vtable = 0x2C12580, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrJointModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
