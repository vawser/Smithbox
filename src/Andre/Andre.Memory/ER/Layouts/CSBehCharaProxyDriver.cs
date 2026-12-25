using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBehCharaProxyDriver. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBehCharaProxyDriver", Vtable = 0x2B93140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSBehCharaProxyDriver
{
    [FieldOffset(0x0)]
    public hkbCharacterControllerDriver Base;

    /// <summary>Character that is moved</summary>
    [FieldOffset(0xB0)]
    [Source("C472B0 reads the modules of the character from it")]
    public ChrIns* Owner;
}
