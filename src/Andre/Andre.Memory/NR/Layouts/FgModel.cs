using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FgModel. The face model of a character</summary>
[GameClass("CS::FgModel", Vtable = 0x2BDB0B8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FgModel
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>The model resources the face is made from</summary>
    [FieldOffset(0x10)]
    [Source("constructor 191C30 stores its argument")]
    public ChrAsmModelRes* ModelRes;

    /// <summary>
    /// The generated face<br/>
    /// Points to a CS::CSFgFgIns<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("constructor 191C30 makes it with the face manager")]
    public nint FgIns;
}
