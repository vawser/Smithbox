using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PlayerWarpToolProbeImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::PlayerWarpToolProbeImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct PlayerWarpToolProbeImp
{
    /// <summary>Connection to the tool on the development PC</summary>
    [FieldOffset(0x8)]
    [Source("assertion text m_pProbe in 1144870; each request is sent through it")]
    public nint Probe;
}
