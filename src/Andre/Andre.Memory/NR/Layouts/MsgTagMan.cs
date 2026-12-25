using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MsgTagManImp</summary>
[GameClass("CS::MsgTagManImp", Vtable = 0x2CAA138, Size = 0x5CA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5CA0)]
public unsafe struct MsgTagMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x5C8C)]
    public byte Unk_5C8C;
}
