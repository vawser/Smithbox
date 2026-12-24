using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDebugChrCreator</summary>
[GameClass("NS_SPRJ::CSDebugChrCreator", Vtable = 0x2A952A8, Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct CSDebugChrCreator
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSDebugChrCreator Base;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;
}
