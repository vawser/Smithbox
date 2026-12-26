using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHkBehCharaProxySceneModifier. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSHkBehCharaProxySceneModifier", Vtable = 0x2B70F18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSHkBehCharaProxySceneModifier
{
    [FieldOffset(0x0)]
    public hkbSceneModifier Base;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
