using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkBehCharaProxySceneModifier. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehCharaProxySceneModifier", Vtable = 0x2B8B078)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSHkBehCharaProxySceneModifier
{
    [FieldOffset(0x0)]
    public hkbSceneModifier Base;
}
