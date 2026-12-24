using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>GameManagerImp</summary>
[GameClass("GameManagerImp", Vtable = 0xEC4D64, Size = 0xEB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xEB0)]
public unsafe struct GameManager
{
    [FieldOffset(0x0)]
    public GameManager_2 Base;

    [FieldOffset(0xDB0)]
    public byte Unk_DB0;

    [FieldOffset(0xDB1)]
    public byte Unk_DB1;

    [FieldOffset(0xDD8)]
    public uint Unk_DD8;

    [FieldOffset(0xDDC)]
    public uint Unk_DDC;

    [FieldOffset(0xDE4)]
    public uint Unk_DE4;

    [FieldOffset(0xDEC)]
    public uint Unk_DEC;

    [FieldOffset(0xDF1)]
    public byte Unk_DF1;

    [FieldOffset(0xDF2)]
    public byte Unk_DF2;

    [FieldOffset(0xDFC)]
    public uint Unk_DFC;

    [FieldOffset(0xE10)]
    public uint Unk_E10;

    [FieldOffset(0xE1C)]
    public byte Unk_E1C;

    [FieldOffset(0xE84)]
    public uint Unk_E84;

    [FieldOffset(0xE88)]
    public uint Unk_E88;

    [FieldOffset(0xE94)]
    public CCallback_GameManagerImp_SteamShutdown_t_0 CCallback_GameManagerImp_SteamShutdown_t_0;
}
