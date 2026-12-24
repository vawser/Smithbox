using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>CCallback&lt;GameManagerImp,SteamShutdown_t,0&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CCallback<GameManagerImp,SteamShutdown_t,0>", Vtable = 0xEC4D50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct CCallback_GameManagerImp_SteamShutdown_t_0
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;
}
