using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSDistViewManagerImp</summary>
[GameClass("CS::CSDistViewManagerImp", Vtable = 0x2A5DB88, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSDistViewManager
{
    [FieldOffset(0x0)] public CSStepLocal_CSDistViewManager Base;
    [FieldOffset(0xB0)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0xE8)] public ulong Unk_E8;
    [FieldOffset(0x100)] public ushort Unk_100;
}
