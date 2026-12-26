using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHkBehCustomManualSelectorGeneratorAdapterImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSHkBehCustomManualSelectorGeneratorAdapterImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSHkBehCustomManualSelectorGeneratorAdapterImpl
{
    /// <summary>Not used in this game.</summary>
    [FieldOffset(0x0)]
    [Source("1042480 has 1009E50 set it to B4EE10, a yes or no question to a character module; no function reads or calls it")]
    public nint SelectCallback;
}
