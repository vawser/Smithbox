using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMsbPartsEne. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMsbPartsEne", Vtable = 0x2A433C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSMsbPartsEne
{
    [FieldOffset(0x0)]
    public CSMsbParts Base;
}
