using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGrassAllocator</summary>
[GameClass("CS::CSGrassAllocator", Vtable = 0x2B7F508, Size = 0x810)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x810)]
public unsafe struct CSGrassAllocator
{
    [FieldOffset(0x0)] public DLAllocator Base;
    [FieldOffset(0x18)] public CSGrassAllocator* Unk_18;
    [FieldOffset(0x24)] public uint Unk_24;
    [FieldOffset(0x5D0)] public CSGrassAllocator* Unk_5D0;
    [FieldOffset(0x5D8)] public ulong Unk_5D8;
    [FieldOffset(0x690)] public float Unk_690;
    [FieldOffset(0x694)] public float Unk_694;
    [FieldOffset(0x698)] public float Unk_698;
    [FieldOffset(0x69C)] public float Unk_69C;
    [FieldOffset(0x6A0)] public ushort Unk_6A0;
    [FieldOffset(0x6B0)] public uint Unk_6B0;
    [FieldOffset(0x740)] public FD4EzUpdateTask_FD4EzTask_CSGrassManager FD4EzUpdateTask_FD4EzTask_CSGrassManager;
    [FieldOffset(0x758)] public CSGrassAllocator* Unk_758;
    [FieldOffset(0x768)] public FD4EzUpdateTask_FD4EzTask_CSGrassManager FD4EzUpdateTask_FD4EzTask_CSGrassManager_768;
    [FieldOffset(0x780)] public CSGrassAllocator* Unk_780;
    [FieldOffset(0x790)] public DLPlainMutex DLPlainMutex;
    [FieldOffset(0x7A8)] public CSGrassAllocator* Unk_7A8;
    [FieldOffset(0x7B0)] public ulong Unk_7B0;
    [FieldOffset(0x7B8)] public ulong Unk_7B8;
    [FieldOffset(0x7C0)] public ulong Unk_7C0;
    [FieldOffset(0x7C8)] public CSGrassAllocator* Unk_7C8;
    [FieldOffset(0x7D0)] public ulong Unk_7D0;
    [FieldOffset(0x7D8)] public ulong Unk_7D8;
    [FieldOffset(0x7E0)] public ulong Unk_7E0;
    [FieldOffset(0x7E8)] public CSGrassAllocator* Unk_7E8;
    [FieldOffset(0x7F0)] public ulong Unk_7F0;
}
