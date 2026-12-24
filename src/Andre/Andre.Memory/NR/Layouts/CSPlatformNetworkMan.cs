using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlatformNetworkManImp</summary>
[GameClass("CS::CSPlatformNetworkManImp", Vtable = 0x2CA4050, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSPlatformNetworkMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x30)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x58)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_58;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xEA)]
    public byte Unk_EA;

    [FieldOffset(0xF0)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;
}
