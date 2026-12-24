using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEmkEventIns</summary>
[GameClass("CS::CSEmkEventIns", Vtable = 0x2A62D40, Size = 0x1B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1B0)]
public unsafe struct CSEmkEventIns
{
    [FieldOffset(0x0)] public CSEventIns Base;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xC0)] public uint Unk_C0;
    [FieldOffset(0xF0)] public CSEzUpdateTask_CSEzRabbitNoUpdateTask EzUpdateTask_CSEzRabbitNoUpdateTask;
    [FieldOffset(0x120)] public uint Unk_120;
}
