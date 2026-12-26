using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ReqReloadRemoteProbeImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::ReqReloadRemoteProbeImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ReqReloadRemoteProbeImp
{
    /// <summary>Connection to the tool on the development PC</summary>
    [FieldOffset(0x8)]
    [Source("assertion text m_pProbe in 1146270; each request is sent through it")]
    public nint Probe;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: is an index into a table; points to a table of 1-byte steps (UInt32); compared with .</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
