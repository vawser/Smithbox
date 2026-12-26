using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkBehaviorStringIdImp. Its size isn't known: the struct ends at the last field found. The names of the behavior events, variables and states</summary>
[GameClass("NS_SPRJ::SprjHkBehaviorStringIdImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjHkBehaviorStringIdImp
{
    /// <summary>Names of the behavior events</summary>
    [FieldOffset(0x0)]
    [Source("1011E90 requests action:/eventNameId.txt, 10131F0 reads it")]
    public nint EventNames;

    /// <summary>Names of the behavior variables</summary>
    [FieldOffset(0x8)]
    [Source("1011E90 requests action:/variableNameId.txt, 10131F0 reads it")]
    public nint VariableNames;

    /// <summary>Names of the behavior states</summary>
    [FieldOffset(0x10)]
    [Source("1011E90 requests action:/stateNameId.txt, 10131F0 reads it")]
    public nint StateNames;
}
