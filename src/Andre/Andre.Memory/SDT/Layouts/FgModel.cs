using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FgModel. Its size isn't known: the struct ends at the last field found. The face model of a character</summary>
[GameClass("NS_SPRJ::FgModel")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct FgModel
{
    /// <summary>The model resources the face is made from</summary>
    [FieldOffset(0x8)]
    [Source("991BE0 asks it for the face model with E7AE60")]
    public ChrAsmModelRes* ModelRes;

    /// <summary>The generated face</summary>
    [FieldOffset(0x10)]
    [Source("E73DD0 clears IsShapeChanged in it once the part models were told")]
    public CSFgFgIns* FgIns;

    /// <summary>Number of users of the face model</summary>
    [FieldOffset(0x24)]
    [Source("991C70 lowers it and hands the model to the delayed delete at 0")]
    public int RefCount;
}
