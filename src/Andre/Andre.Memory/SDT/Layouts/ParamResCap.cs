using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ParamResCap</summary>
[GameClass("NS_SPRJ::ParamResCap", Vtable = 0x2B976B8, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct ParamResCap
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Not named yet. Seen: is an index into a table; compared with 6; set to 7.</summary>
    [FieldOffset(0x68)]
    public uint Unk_68;
}
