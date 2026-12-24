using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSInitSyncStep</summary>
[GameClass("CS::CSInitSyncStep", Vtable = 0x2CA0F78, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSInitSyncStep
{
    [FieldOffset(0x0)] public CSStepLocal_CSInitSyncStep Base;
    [FieldOffset(0xD8)] public byte Unk_D8;
}
