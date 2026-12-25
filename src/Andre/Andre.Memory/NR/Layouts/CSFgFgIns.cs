using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFgFgIns. The generated face of a character: the face values and the FaceGen face made from them</summary>
[GameClass("CS::CSFgFgIns", Vtable = 0x2BDAF40, Size = 0x3D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D8)]
public unsafe struct CSFgFgIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The face model this face belongs to</summary>
    [FieldOffset(0x8)]
    [Source("constructor 190A20 stores its argument, the model that makes it (191C30)")]
    public FgModel* Model;

    /// <summary>
    /// Control data that says what each face value does to the shape<br/>
    /// Points to a CS::CSFgCtlIns<br/>
    /// </summary>
    [FieldOffset(0x10)]
    [Source("constructor 190A20 stores its argument")]
    public nint ControlIns;

    /// <summary>True until the thread was told to make the changed texture</summary>
    [FieldOffset(0x20)]
    [Source("AE97E0 has the texture made again (191B70) when it is set and clears it")]
    public bool IsTextureChanged;

    /// <summary>True until all part models were told to take the changed shape</summary>
    [FieldOffset(0x21)]
    [Source("AE97E0 has the shape of a part model made again (191B60) when it is set; AE0220 clears it after the 31 part models")]
    public bool IsShapeChanged;

    /// <summary>Buffers for the changed vertices of each of the eight model parts</summary>
    [FieldOffset(0x28)]
    [Source("constructor 190A20 makes eight tagMorphParam of 20h bytes")]
    public fixed byte MorphParams[256];

    /// <summary>Saved face settings of the character</summary>
    [FieldOffset(0x128)]
    [Source("constructor 190A20 stores its argument")]
    public nint FaceData;

    /// <summary>FaceRangeParam row with the lowest values, always 1</summary>
    [FieldOffset(0x330)]
    [Source("constructor 190A20 looks row 1 up with E8D150")]
    public int RangeMinId;

    /// <summary>The FaceRangeParam row with the lowest values</summary>
    [FieldOffset(0x338)]
    [Source("constructor 190A20 has E8D150 look row 1 up for it")]
    public nint RangeMinRow;

    /// <summary>FaceRangeParam row with the highest values, always 2</summary>
    [FieldOffset(0x340)]
    [Source("constructor 190A20 looks row 2 up with E8D150")]
    public int RangeMaxId;

    /// <summary>The FaceRangeParam row with the highest values</summary>
    [FieldOffset(0x348)]
    [Source("constructor 190A20 has E8D150 look row 2 up for it")]
    public nint RangeMaxRow;

    /// <summary>True if the face values are applied</summary>
    [FieldOffset(0x3D4)]
    [Source("constructor 190A20 sets it, as in ER, where the changes of the face do nothing without it")]
    public bool IsEnabled;
}
