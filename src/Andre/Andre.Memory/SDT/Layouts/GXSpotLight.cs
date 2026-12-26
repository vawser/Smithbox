using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSpotLight. Light that shines in a cone.</summary>
[GameClass("GXSR::GXSpotLight", Vtable = 0x3249378, Size = 0x370)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x370)]
public unsafe struct GXSpotLight
{
    [FieldOffset(0x0)]
    public GXLightBase Base;

    /// <summary>Place and direction of the light.</summary>
    [FieldOffset(0x190)]
    [Source("1537A0 stores the matrix it is given; 210430 returns the last row as the position")]
    public Matrix4x4 WorldMatrix;

    [FieldOffset(0x1D0)]
    [Source("2110A0 works it out from the two angles and distances below")]
    public Matrix4x4 ProjectionMatrix;

    [FieldOffset(0x210)]
    [Source("210F20 stores it, a hundredth of FarDistance when it is 0 or less")]
    public float NearDistance;

    /// <summary>Distance the light reaches.</summary>
    [FieldOffset(0x214)]
    [Source("210F20 stores it, at least 1 when the light is not usable")]
    public float FarDistance;

    /// <summary>Full angle of the light upwards and downwards, in radians.</summary>
    [FieldOffset(0x218)]
    [Source("210F20 stores it; 2110A0 makes the height of the projection from half of it")]
    public float VerticalAngle;

    /// <summary>Full angle of the light to the sides, in radians.</summary>
    [FieldOffset(0x21C)]
    [Source("210F20 stores it; 2110A0 makes the width of the projection from half of it")]
    public float HorizontalAngle;

    [FieldOffset(0x220)]
    [Source("2110A0 divides the tangent of half the horizontal angle by that of half the vertical one")]
    public float AspectRatio;

    /// <summary>Not named yet. Seen: set to the result of 2384A98; passed as xmm3 to 20D9C0; used in mulss with GXSR::GXLightBase+A4 Priority.</summary>
    [FieldOffset(0x224)]
    public float Unk_224;

    /// <summary>Shortest time in seconds for the light to fade down and come back.</summary>
    [FieldOffset(0x240)]
    [Source("debug menu 387F80, called by 211660, lists it as \"blinkCycleMin\"; 387DF0 takes a random length from it to BlinkCycleMax")]
    public float BlinkCycleMin;

    /// <summary>Longest time in seconds for the light to fade down and come back.</summary>
    [FieldOffset(0x244)]
    [Source("debug menu 387F80 lists it as \"blinkCycleMax\"; no blinking when both are 0 (387DF0)")]
    public float BlinkCycleMax;

    /// <summary>Lowest brightness while blinking.</summary>
    [FieldOffset(0x248)]
    [Source("debug menu 387F80 lists it as \"blinkFactorMin\"; starts at 1")]
    public float BlinkFactorMin;

    /// <summary>Highest brightness while blinking.</summary>
    [FieldOffset(0x24C)]
    [Source("387DF0 goes from it down to BlinkFactorMin and back in each cycle; the constructor sets 1")]
    public float BlinkFactorMax;

    /// <summary>Length of the current blink: from full brightness down to the lowest and back.</summary>
    [FieldOffset(0x250)]
    [Source("387DF0 picks the next one between BlinkCycleMin and BlinkCycleMax")]
    public float BlinkCycle;

    /// <summary>Time since the current blink began.</summary>
    [FieldOffset(0x254)]
    [Source("387DF0 sets it to 0 and picks a new length once it is above BlinkCycle")]
    public float BlinkTimer;

    /// <summary>Current brightness from the blinking.</summary>
    [FieldOffset(0x258)]
    [Source("387DF0 sets it to 1 without blinking; 3892E0 uses it for the drawn light")]
    public float BlinkFactor;

    /// <summary>The eight corners of the space the light reaches, seen from the light itself.</summary>
    [FieldOffset(0x260)]
    [Source("2110A0 stores the corners of the projection there; 210440 works out the radius of the light from the smallest and largest of them")]
    public nint Corners;

    /// <summary>Number of points in Corners.</summary>
    [FieldOffset(0x268)]
    [Source("the constructor 210700 sets 8")]
    public int CornerCount;

    /// <summary>Same as WorldMatrix.</summary>
    [FieldOffset(0x270)]
    [Source("1537A0 stores the given matrix there as well; 211610 copies WorldMatrix to it when the light moves")]
    public Matrix4x4 WorldMatrixCopy;

    [FieldOffset(0x330)]
    [Source("2114F0 sets it when it stores the name of a texture; 210A50 loads no texture without it")]
    public bool HasTexture;

    /// <summary>Not named yet. Seen: set to 1.</summary>
    [FieldOffset(0x331)]
    public byte Unk_331;

    /// <summary>Name of the texture the light throws.</summary>
    [FieldOffset(0x338)]
    [Source("2114F0 stores it (123F00); 210A50 looks the texture up by it")]
    public DLString TextureName;

    /// <summary>Texture the light throws on what it hits.</summary>
    [FieldOffset(0x368)]
    [Source("210A50 gets it from the texture repository by TextureName; 2109A0 releases it")]
    public nint Texture;
}
