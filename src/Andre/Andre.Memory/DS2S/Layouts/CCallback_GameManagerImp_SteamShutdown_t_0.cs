using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>CCallback&lt;GameManagerImp,SteamShutdown_t,0&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CCallback<GameManagerImp,SteamShutdown_t,0>", Vtable = 0x10C4C48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CCallback_GameManagerImp_SteamShutdown_t_0
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
