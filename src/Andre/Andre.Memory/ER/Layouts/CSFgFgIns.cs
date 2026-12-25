using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFgFgIns. The generated face of a character: the face values and the FaceGen face made from them</summary>
[GameClass("CS::CSFgFgIns", Vtable = 0x29D33C0, Size = 0x3D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D8)]
public unsafe struct CSFgFgIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The face model this face belongs to</summary>
    [FieldOffset(0x8)]
    [Source("constructor 1E4B50 stores its argument, the model that makes it")]
    public FgModel* Model;

    /// <summary>Control data that says what each face value does to the shape</summary>
    [FieldOffset(0x10)]
    [Source("constructor 1E4B50 stores its argument and makes the FaceGen face from its control data")]
    public CSFgCtlIns* ControlIns;

    /// <summary>Not named yet. Seen: set to a new object of D8h bytes; points to an object: reads its +28 (UInt64); points to an object: reads its +58 (UInt64).</summary>
    [FieldOffset(0x18)]
    public CSFgFgIns_18* Unk_18;

    /// <summary>True until the thread was told to make the changed texture</summary>
    [FieldOffset(0x20)]
    [Source("1E67E0 sets it with the texture values; 9F6950 has 1EC730 make the texture (thread message 0, done in 1EA350) when it is set and clears it")]
    public bool IsTextureChanged;

    /// <summary>True until all part models were told to take the changed shape</summary>
    [FieldOffset(0x21)]
    [Source("1E67E0 sets it with the shape values; 9F6950 has the shape of a part model made again (1EC690, thread message 1) when it is set; 9EE140 clears it after the 27 part models")]
    public bool IsShapeChanged;

    /// <summary>Buffers for the changed vertices of each of the eight model parts</summary>
    [FieldOffset(0x28)]
    [Source("constructor 1E4B50 makes eight tagMorphParam of 20h bytes, one for each model part, with room for the vertices of the part")]
    public fixed byte MorphParams[256];

    /// <summary>Saved face settings of the character</summary>
    [FieldOffset(0x128)]
    [Source("constructor 1E4B50 stores its argument; 1E5710 reads the face bytes from it")]
    public nint FaceData;

    /// <summary>Age of the face</summary>
    [FieldOffset(0x130)]
    [Source("1E5710 makes it from the age byte and FaceRangeParam.age; 1E67E0 passes it to 111630 for shape and texture")]
    public float Age;

    /// <summary>Gender of the face</summary>
    [FieldOffset(0x134)]
    [Source("1E5710 makes it from the gender byte and FaceRangeParam.gender; 1E67E0 passes it to 1116E0")]
    public float Gender;

    /// <summary>How far the shape is exaggerated</summary>
    [FieldOffset(0x138)]
    [Source("1E5710 makes it from its byte and FaceRangeParam.caricatureGeometry; 1E67E0 passes it to 111780")]
    public float CaricatureGeometry;

    /// <summary>How far the texture is exaggerated; not used</summary>
    [FieldOffset(0x13C)]
    [Source("1E5710 makes it from its byte and FaceRangeParam.caricatureTexture; nothing passes it on")]
    public float CaricatureTexture;

    /// <summary>Shape values of the face</summary>
    [FieldOffset(0x140)]
    [Source("1E5710 fills it from the 61 shape bytes and FaceRangeParam.faceGeoData; 1E70A0 applies an entry")]
    public fixed float FaceGeoData[61];

    /// <summary>Texture values of the face</summary>
    [FieldOffset(0x234)]
    [Source("1E5710 fills it from the 36 texture bytes and FaceRangeParam.faceTexData; 1E70A0 applies an entry")]
    public fixed float FaceTexData[36];

    /// <summary>Asymmetric shape values of the face</summary>
    [FieldOffset(0x2C4)]
    [Source("1E5710 fills it from the asymmetry bytes over a fixed range; 1E67E0 applies them first")]
    public fixed float FaceGeoAsymData[27];

    /// <summary>FaceRangeParam row with the lowest values, always 1</summary>
    [FieldOffset(0x330)]
    [Source("constructor 1E4B50 looks row 1 up with D3C280")]
    public int RangeMinId;

    /// <summary>The FaceRangeParam row with the lowest values</summary>
    [FieldOffset(0x338)]
    [Source("constructor 1E4B50 looks it up; 1E5710 takes the lowest value of each setting from it")]
    public nint RangeMinRow;

    /// <summary>FaceRangeParam row with the highest values, always 2</summary>
    [FieldOffset(0x340)]
    [Source("constructor 1E4B50 looks row 2 up with D3C280")]
    public int RangeMaxId;

    /// <summary>The FaceRangeParam row with the highest values</summary>
    [FieldOffset(0x348)]
    [Source("constructor 1E4B50 looks it up; 1E5710 takes the highest value of each setting from it")]
    public nint RangeMaxRow;

    /// <summary>True if the face values are applied</summary>
    [FieldOffset(0x3D4)]
    [Source("constructor 1E4B50 sets it; 1E5710, 1E5570 and 1E54E0 do nothing without it")]
    public bool IsEnabled;
}
