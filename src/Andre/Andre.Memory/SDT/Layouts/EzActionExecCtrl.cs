using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EzActionExecCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::EzActionExecCtrl", Vtable = 0x29481E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D)]
public unsafe struct EzActionExecCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 5AC7C0 virtual NS_SPRJ::EzActionExecCtrl[8]; set to 0.</summary>
    [FieldOffset(0x18)]
    public uint Unk_18;

    /// <summary>Not named yet. Seen: returned by 5AC7A0 virtual NS_SPRJ::EzActionExecCtrl[0]; set to 0.</summary>
    [FieldOffset(0x1C)]
    public byte Unk_1C;
}
