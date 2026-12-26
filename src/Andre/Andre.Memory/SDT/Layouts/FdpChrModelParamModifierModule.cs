using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FdpChrModelParamModifierModule</summary>
[GameClass("NS_SPRJ::FdpChrModelParamModifierModule", Vtable = 0x2A82B28, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FdpChrModelParamModifierModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::FdpChrModelParamModifierModule+20; set to the result of B9C010; is an index into a table.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to a calculation with the result of B9C010; compared with NS_SPRJ::FdpChrModelParamModifierModule+18; compared with a calculation with NS_SPRJ::FdpChrModelParamModifierModule+18.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: set to a calculation with the result of B9C010; compared with NS_SPRJ::FdpChrModelParamModifierModule+20; sub NS_SPRJ::FdpChrModelParamModifierModule+18.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
