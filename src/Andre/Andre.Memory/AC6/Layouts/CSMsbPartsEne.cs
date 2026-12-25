using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMsbPartsEne</summary>
[GameClass("CS::CSMsbPartsEne", Vtable = 0x382BEB0, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSMsbPartsEne
{
    [FieldOffset(0x0)]
    public CSMsbParts Base;

    /// <summary>Not named yet. Seen: compared with -1; passed as rdx to 1546830.</summary>
    [FieldOffset(0x54)]
    public uint Unk_54;
}
