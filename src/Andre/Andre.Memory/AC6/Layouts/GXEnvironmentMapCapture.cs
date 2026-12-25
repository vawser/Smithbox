using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXRenderingSystem points to at 0x13C30. It has no vtable, so the game doesn't tell its name. Draws the scene into the six faces of a cube map, one face per step, then filters it for diffuse and specular light.</summary>
[GameClass("GXSR::GXRenderingSystem+13C30")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18DF8)]
public unsafe struct GXEnvironmentMapCapture
{
    [FieldOffset(0x0)]
    [Source("function 23B7660 sets it up with 231EAD0; 23B6F10 and 2673760 give it the light and the camera of the face")]
    public GXSceneContext FaceContext;

    /// <summary>Cube map as drawn, before filtering.</summary>
    [FieldOffset(0xC640)]
    [Source("function 2673760 draws the faces into it; 23B7040 copies it into WorkingCube")]
    public GXTextureCube* CapturedCube;

    /// <summary>Cube the filters work from, so that capturing can go on.</summary>
    [FieldOffset(0xC648)]
    [Source("function 23B7040 copies CapturedCube into it once all faces are drawn; 23B9F10 gives it to both filters")]
    public GXTextureCube* WorkingCube;

    /// <summary>Not 0 while a capture is asked for.</summary>
    [FieldOffset(0xC650)]
    [Source("function 23B9CC0 sets it to 2 when a capture is asked for and does nothing while it isn't 0; 23B7040 captures only while it isn't 0")]
    public int CaptureRequest;

    /// <summary>1 while faces are drawn, 2 once they are drawn and copied. At 2 and 3 no new copy is made, at 4 the capture stops.</summary>
    [FieldOffset(0xC654)]
    [Source("function 23B9CC0 sets 1 at the start, 23B7040 sets 2 once all faces are drawn and copied; both test for 2, 3 and 4 as well, but no code was found that sets 3 or 4")]
    public int CaptureState;

    [FieldOffset(0xC658)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;

    /// <summary>The capture runs all the time.</summary>
    [FieldOffset(0xC688)]
    [Source("functions 23B7040 and 23B6F10 capture even when CaptureRequest is 0; 23B9CC0 refuses requests while it is set")]
    public bool IsForced;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xC689)]
    public byte Unk_C689;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0xC690)]
    public ulong Unk_C690;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0xC698)]
    public ulong Unk_C698;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0xC6A0)]
    public ulong Unk_C6A0;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0xC6A8)]
    public ulong Unk_C6A8;

    /// <summary>Not named yet. Seen: passed as r9 to 2412DF0; set to argument rdx.</summary>
    [FieldOffset(0xC6B0)]
    public byte Unk_C6B0;

    /// <summary>Not named yet. Seen: passed as r8 to 2412DF0.</summary>
    [FieldOffset(0xC6B1)]
    public byte Unk_C6B1;

    /// <summary>Not named yet. Seen: compared with 0; set through 22EB7A0 to 1, by 139EB00 step "CsEnvMapCaptureIns::STEP_Initialize"; copied to another object.</summary>
    [FieldOffset(0xC6B2)]
    public byte Unk_C6B2;

    /// <summary>Hides what is below the horizon in the capture.</summary>
    [FieldOffset(0xC6B3)]
    [Source("function 2673760: when set, the lower half of the side faces and the whole down face are drawn over; the up face is left alone")]
    public bool CoversLowerHalf;

    /// <summary>Face being drawn (0-5).</summary>
    [FieldOffset(0xC6B4)]
    [Source("functions 23B7040 and 2673310 set and read it as the cube face to draw")]
    public int FaceIndex;

    /// <summary>Place the environment is captured from.</summary>
    [FieldOffset(0xC6B8)]
    [Source("function 2673760 puts it in place of the camera's position when it isn't zero")]
    public Vector3 CapturePosition;

    [FieldOffset(0xC6C8)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_C6C8;

    [FieldOffset(0xC701)]
    [Source("functions 23B6D30 and 23B9EA0 don't run DiffuseFilter when it is set; 23B9CC0 sets it when no name for the diffuse cube is given")]
    public bool SkipDiffuseFilter;

    /// <summary>Filtered cube map for diffuse light.</summary>
    [FieldOffset(0xC708)]
    [Source("function 23B9880 makes it with DiffuseSize and DiffuseMipCount; the result of DiffuseFilter")]
    public GXTextureCube* DiffuseCube;

    [FieldOffset(0xC718)]
    [Source("function 23B7660 makes it with the values from C77C")]
    public GXEnvMapFilter* DiffuseFilter;

    [FieldOffset(0xC720)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_C720;

    [FieldOffset(0xC759)]
    [Source("functions 23B6D30 and 23B9EA0 don't run SpecularFilter when it is set")]
    public bool SkipSpecularFilter;

    /// <summary>Filtered cube map for specular light.</summary>
    [FieldOffset(0xC760)]
    [Source("function 23B9880 makes it with SpecularSize and SpecularMipCount; the result of SpecularFilter")]
    public GXTextureCube* SpecularCube;

    [FieldOffset(0xC770)]
    [Source("function 23B7660 makes it with the values from C790")]
    public GXEnvMapFilter* SpecularFilter;

    /// <summary>Width of a captured cube face in pixels.</summary>
    [FieldOffset(0xC778)]
    [Source("starts at 512 in 23B7660; 23B81F0 rebuilds the textures when another size is set")]
    public int CaptureSize;

    /// <summary>Always off: tells the filter to work for diffuse light.</summary>
    [FieldOffset(0xC77C)]
    [Source("function 23B7660 sets it to 0 at the start of the five values it passes to DiffuseFilter; the same byte is 1 for SpecularFilter")]
    public bool DiffuseIsSpecular;

    /// <summary>Width of a diffuse cube face in pixels.</summary>
    [FieldOffset(0xC780)]
    [Source("function 23B9880 makes DiffuseCube with it; starts at 8")]
    public int DiffuseSize;

    /// <summary>Samples taken for each pixel of the diffuse cube.</summary>
    [FieldOffset(0xC784)]
    [Source("function 23B7660 starts it at 9192, in the place of the sample count of the values passed to DiffuseFilter")]
    public int DiffuseSampleCount;

    [FieldOffset(0xC788)]
    [Source("function 23B9880 makes DiffuseCube with it; starts at 1")]
    public int DiffuseMipCount;

    /// <summary>Always on: tells the filter to work for specular light.</summary>
    [FieldOffset(0xC790)]
    [Source("function 23B7660 sets it to 1 at the start of the five values it passes to SpecularFilter; the same byte is 0 for DiffuseFilter")]
    public bool SpecularIsSpecular;

    /// <summary>Width of a specular cube face in pixels.</summary>
    [FieldOffset(0xC794)]
    [Source("function 23B9880 makes SpecularCube and WorkingCube with it; starts at 128")]
    public int SpecularSize;

    /// <summary>Samples taken for each pixel of the specular cube.</summary>
    [FieldOffset(0xC798)]
    [Source("function 23B7660 starts it at 1024, in the place of the sample count of the values passed to SpecularFilter")]
    public int SpecularSampleCount;

    [FieldOffset(0xC79C)]
    [Source("function 23B9880 makes SpecularCube and WorkingCube with it; starts at 7")]
    public int SpecularMipCount;

    /// <summary>Near plane used for the capture.</summary>
    [FieldOffset(0xC7A4)]
    [Source("function 2673760 puts it in place of the camera's NearClip when it isn't 0")]
    public float NearClip;

    /// <summary>Not named yet. Seen: compared with 2; set to 2.</summary>
    [FieldOffset(0xC7A8)]
    public uint Unk_C7A8;

    /// <summary>Second scene context, beside the one at the start.</summary>
    [FieldOffset(0xC7B0)]
    [Source("function 23B7660 sets it up in place with 231EAD0, like FaceContext")]
    public GXSceneContext SecondContext;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; returned by 23B7650.</summary>
    [FieldOffset(0x18DF0)]
    public ulong Unk_18DF0;
}
