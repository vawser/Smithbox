using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EzActionExecCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EzActionExecCtrl", Vtable = 0x2BF9CF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D)]
public unsafe struct EzActionExecCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: returned by 28ACF0 virtual CS::EzActionExecCtrl[8]; set to 0.</summary>
    [FieldOffset(0x18)]
    public uint Unk_18;

    /// <summary>Not named yet. Seen: returned by 28ACD0 virtual CS::EzActionExecCtrl[0]; set to 0.</summary>
    [FieldOffset(0x1C)]
    public byte Unk_1C;
}
