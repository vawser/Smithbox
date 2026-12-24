using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GameManagerImp</summary>
[GameClass("GameManagerImp", Vtable = 0x10C4C68, Size = 0x2580)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2580)]
public unsafe struct GameManager
{
    [FieldOffset(0x0)]
    public GameManager_2 Base;

    [FieldOffset(0x2460)]
    public byte Unk_2460;

    [FieldOffset(0x2461)]
    public byte Unk_2461;

    [FieldOffset(0x2484)]
    public float Unk_2484;

    [FieldOffset(0x2488)]
    public ulong Unk_2488;

    [FieldOffset(0x2490)]
    public ulong Unk_2490;

    [FieldOffset(0x24A0)]
    public ulong Unk_24A0;

    [FieldOffset(0x24AC)]
    public uint Unk_24AC;

    [FieldOffset(0x24B1)]
    public byte Unk_24B1;

    [FieldOffset(0x24B2)]
    public byte Unk_24B2;

    [FieldOffset(0x24BC)]
    public ulong Unk_24BC;

    [FieldOffset(0x24D0)]
    public uint Unk_24D0;

    [FieldOffset(0x24DC)]
    public byte Unk_24DC;

    [FieldOffset(0x2548)]
    public ulong Unk_2548;

    [FieldOffset(0x2550)]
    public ulong Unk_2550;

    [FieldOffset(0x2560)]
    public CCallback_GameManagerImp_SteamShutdown_t_0 CCallback_GameManagerImp_SteamShutdown_t_0;
}
