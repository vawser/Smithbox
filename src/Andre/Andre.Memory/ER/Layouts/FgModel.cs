using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FgModel. The face model of a character</summary>
[GameClass("CS::FgModel", Vtable = 0x29D42C0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FgModel
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>The model resources the face is made from</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument")]
    public ChrAsmModelRes* ModelRes;

    /// <summary>The generated face</summary>
    [FieldOffset(0x18)]
    [Source("made here with the face manager; freed with the model")]
    public CSFgFgIns* FgIns;
}
