using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventControlEzState</summary>
[GameClass("CS::CSEventControlEzState", Vtable = 0x2CDEAF8, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSEventControlEzState
{
    [FieldOffset(0x0)]
    public CSStepLocal_CSEventControlEzState Base;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;
}
