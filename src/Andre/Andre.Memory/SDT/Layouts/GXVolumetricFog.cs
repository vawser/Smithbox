using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXSkySimulation points to at 0x20. It has no vtable, so the game doesn't tell its name. Fog calculated in a 3D grid in front of the camera, lit by the sun and by local lights.</summary>
[GameClass("GXSR::GXSkySimulation+20", Size = 0x2C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C0)]
public unsafe struct GXVolumetricFog
{
    [FieldOffset(0x0)]
    [Source("3A2BE0 makes the textures with it")]
    public nint Allocator;

    [FieldOffset(0x8)]
    [Source("3A2910 loads \"GXVolumetricFog_WriteInScattering\"")]
    public nint WriteInScatteringShader;

    [FieldOffset(0x10)]
    [Source("3A2910 loads \"GXVolumetricFog_WriteInScatteringShadowed\", or keeps the plain one when it is missing")]
    public nint WriteInScatteringShadowedShader;

    [FieldOffset(0x18)]
    [Source("3A2910 loads \"GXVolumetricFog_WriteInScatteringPreShadowed\"")]
    public nint WriteInScatteringPreShadowedShader;

    [FieldOffset(0x20)]
    [Source("3A2910 loads \"GXVolumetricFog_SolveVolumetricFog\"")]
    public nint SolveVolumetricFogShader;

    [FieldOffset(0x28)]
    [Source("3A2910 loads \"GXVolumetricFog_WriteLocalDensityBox\"")]
    public nint WriteLocalDensityBoxShader;

    [FieldOffset(0x30)]
    [Source("3A2910 loads \"GXVolumetricFog_WriteLocalLightPoint\"")]
    public nint WriteLocalLightPointShader;

    [FieldOffset(0x38)]
    [Source("3A2910 loads \"GXVolumetricFog_WriteLocalLightSpot\"")]
    public nint WriteLocalLightSpotShader;

    [FieldOffset(0x40)]
    [Source("3A2910 loads \"GXVolumetricFog_ClearDensityAndLightBuffer\"")]
    public nint ClearDensityAndLightShader;

    [FieldOffset(0x48)]
    [Source("3A2910 loads \"GXVolumetricFog_GenerateSceneMaxDepth\"")]
    public nint SceneMaxDepthShader;

    [FieldOffset(0x50)]
    [Source("3A2910 loads \"GXVolumetricFog_GenerateSceneMaxDepthH\"")]
    public nint SceneMaxDepthHShader;

    [FieldOffset(0x58)]
    [Source("3A2910 loads \"GXVolumetricFog_GenerateSceneMaxDepthV\"")]
    public nint SceneMaxDepthVShader;

    [FieldOffset(0x60)]
    [Source("3A2910 loads \"GXVolumetricFog_DirLightShadow\"")]
    public nint LightShadowShader;

    /// <summary>Sunlight shadow in the fog, mixed with that of the last frame.</summary>
    [FieldOffset(0x68)]
    [Source("3A2910 loads \"GXVolumetricFog_DirLightShadowReproj\"")]
    public nint LightShadowReprojShader;

    /// <summary>As LightShadowReprojShader, with rotated samples.</summary>
    [FieldOffset(0x70)]
    [Source("3A2910 loads \"GXVolumetricFog_DirLightShadowReprojRot\"")]
    public nint LightShadowReprojRotShader;

    [FieldOffset(0x78)]
    [Source("3A2910 loads \"GXVolumetricFog_FullScreenQuad\"")]
    public nint VertexShader;

    /// <summary>Puts the fog on the scene.</summary>
    [FieldOffset(0x80)]
    [Source("3A2910 loads \"GXVolumetricFog_SceneComposite\"")]
    public nint CompositePixelShader;

    [FieldOffset(0x88)]
    [Source("3A2910 loads \"GXVolumetricFog_SceneComposite_Transmittance\"")]
    public nint CompositeTransmittancePixelShader;

    [FieldOffset(0x90)]
    [Source("3A2910 loads \"GXVolumetricFog_SceneComposite_InScattering\"")]
    public nint CompositeInScatteringPixelShader;

    [FieldOffset(0x98)]
    [Source("3A2910 loads \"GXVolumetricFog_CancelInScattering\"")]
    public nint CancelInScatteringPixelShader;

    [FieldOffset(0xA0)]
    [Source("39ED10 stores it from its arguments; 3A2BE0 limits GridWidth to a quarter of it")]
    public int ScreenWidth;

    [FieldOffset(0xA4)]
    [Source("39ED10 stores it from its arguments; 3A2BE0 limits GridHeight to a quarter of it")]
    public int ScreenHeight;

    /// <summary>Width of the fog grid.</summary>
    [FieldOffset(0xAC)]
    [Source("3A2BE0 makes the 3D textures with it, at most 280h")]
    public int GridWidth;

    /// <summary>Height of the fog grid.</summary>
    [FieldOffset(0xB0)]
    [Source("3A2BE0 makes the 3D textures with it, at most 280h")]
    public int GridHeight;

    /// <summary>Depth slices of the fog grid.</summary>
    [FieldOffset(0xB4)]
    [Source("3A2BE0 makes the 3D textures with it, 4 to 80h")]
    public int GridDepth;

    [FieldOffset(0xB8)]
    [Source("3A2910 makes it from VertexShader; 3A0F00 draws with it")]
    public nint InputLayout;

    /// <summary>The finished fog.</summary>
    [FieldOffset(0xC0)]
    [Source("3A2BE0 makes it with two slices more than the grid; the menu 3A5820 shows it as \"VolumetricFog Tex\"")]
    public GXTexture3D* VolumeFogTexture;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Farthest scene depth of each column of the grid.</summary>
    [FieldOffset(0xD0)]
    [Source("3A2BE0 makes it with the size of the grid; the menu 3A5820 shows it as \"SceneMaxDepth\"")]
    public GXTexture2D* SceneMaxDepthTexture;

    /// <summary>Work image between the horizontal and the vertical step.</summary>
    [FieldOffset(0xD8)]
    [Source("the menu 3A5820 shows it as \"SceneMaxDepthH\"; 3A2BE0 makes it GridWidth wide and half the screen high; 3A1A80 writes it first and SceneMaxDepthTexture after it")]
    public GXTexture2D* SceneMaxDepthHTexture;

    [FieldOffset(0xE0)]
    [Source("39ED10 makes it with 4C0h bytes; 39FFE0 fills it each frame")]
    public nint ConstantBuffer;

    /// <summary>Made but not used by the drawing code.</summary>
    [FieldOffset(0xF0)]
    [Source("39ED10 makes it with 70h bytes; only 39EE50 and the destructor 39EBA0 use it again, to release it; the drawing functions 39FFE0, 3A0F00 and their parts do not have its offset")]
    public nint ConstantBuffer2;

    /// <summary>Values of the local lights.</summary>
    [FieldOffset(0x100)]
    [Source("39ED10 makes it with 80h bytes; 3A20E0 fills it for each batch of local lights and draws with WriteLocalLightPointShader and WriteLocalLightSpotShader")]
    public nint LocalLightConstantBuffer;

    /// <summary>First of the two 32 bit grids the light and density of the fog are collected in; what each holds is only known to the shaders.</summary>
    [FieldOffset(0x110)]
    [Source("3A2BE0 makes it with the size of the grid; 3A1D10 writes it with the in-scattering shader, 3A20E0 adds the local lights, 3A26C0 makes VolumeFogTexture from it")]
    public GXTexture3D* ScatteringTexture0;

    /// <summary>Second of the two grids the light and density of the fog are collected in.</summary>
    [FieldOffset(0x118)]
    [Source("bound beside ScatteringTexture0 by 3A1D10, 3A20E0 and 3A26C0")]
    public GXTexture3D* ScatteringTexture1;

    /// <summary>Sunlight shadow in the fog, of this and of the last frame.</summary>
    [FieldOffset(0x120)]
    [Source("the menu 3A5820 shows both as \"Light Shadow\"; 3A2BE0 makes them in a loop of two; 3A1EF0 writes the one LightShadowIndex picks")]
    public fixed ulong LightShadowTextures[2];

    [FieldOffset(0x130)]
    [Source("the menu 3A5820 shows it as \"Light Shadow(R)\"; 39FFE0 reads it")]
    public GXTexture3D* LightShadowResultTexture;

    /// <summary>Which of the two shadow textures is written in the next frame.</summary>
    [FieldOffset(0x138)]
    [Source("39F000 stores it for the frame and then switches it between 0 and 1 while EnableReproj is set, else sets 0")]
    public int LightShadowIndex;

    [FieldOffset(0x13C)]
    [Source("39F000 counts it up each frame and starts again at JitterCount, or at 4 with EnableSampleRotation")]
    public int JitterIndex;

    [FieldOffset(0x140)]
    [Source("39F000 sets it after keeping the camera of the frame and only then uses LastViewMatrix; 3A2BE0 clears it when the textures are made again")]
    public bool HasLastFrame;

    [FieldOffset(0x144)]
    [Source("39F000 copies NearDepth here at the end, after multiplying it by GameScale")]
    public float LastNearDepth;

    [FieldOffset(0x148)]
    [Source("39F000 copies FarDepth here at the end, after multiplying it by GameScale")]
    public float LastFarDepth;

    [FieldOffset(0x14C)]
    [Source("39F000 copies NearOffset here at the end, both already multiplied by GameScale")]
    public float LastNearOffset;

    /// <summary>Camera of the last frame, for reusing its shadows.</summary>
    [FieldOffset(0x160)]
    [Source("39F000 keeps the camera's matrix here at the end and combines it with the new one in the next frame")]
    public fixed float LastViewMatrix[16];

    /// <summary>Debug switch: the area's settings no longer overwrite the values below.</summary>
    [FieldOffset(0x1A0)]
    [Source("label in the menu 3A5820; 3A15B0 changes nothing while it is set")]
    public bool IgnoreParamFromOutside;

    /// <summary>Fog wanted by the settings of the area.</summary>
    [FieldOffset(0x1A1)]
    [Source("menu 3A5820 \"Enable\"; 3A15B0 copies it from the area's settings; 39F000 does nothing without it")]
    public bool IsActive;

    /// <summary>Fog allowed by the graphics settings.</summary>
    [FieldOffset(0x1A2)]
    [Source("39ED10 and 13DD90 copy VolumetricFogEnabled of the quality settings; 39F000 and 3A14D0 need it")]
    public bool IsEnabled;

    [FieldOffset(0x1A8)]
    [Source("menu 3A5820; 3A2BE0 scales it by the quality settings into GridWidth")]
    public int VolumeWidth;

    [FieldOffset(0x1AC)]
    [Source("menu 3A5820; 3A2BE0 makes GridDepth from it")]
    public int VolumeDepth;

    /// <summary>Distance where the grid starts.</summary>
    [FieldOffset(0x1B0)]
    [Source("menu 3A5820")]
    public float NearDepth;

    /// <summary>Distance where the grid ends.</summary>
    [FieldOffset(0x1B4)]
    [Source("menu 3A5820; 39F000 spreads the slices up to it")]
    public float FarDepth;

    /// <summary>Higher values spread the slices more evenly.</summary>
    [FieldOffset(0x1B8)]
    [Source("menu 3A5820; 39F000 adds it to the distances before taking the logarithm")]
    public float NearOffset;

    /// <summary>Factor for all distances of the fog.</summary>
    [FieldOffset(0x1BC)]
    [Source("menu 3A5820; 39E7E0 multiplies the depths and light distances by it")]
    public float GameScale;

    /// <summary>When the fog is put on the scene: 0 after the lighting, 1 after the water.</summary>
    [FieldOffset(0x1C0)]
    [Source("menu 3A5820 with \"AfterDeferred\" as 0 and \"AfterWater\" as 1")]
    public int DrawTiming;

    [FieldOffset(0x1C4)]
    [Source("menu 3A5820")]
    public bool EnableAnalyticalFog;

    /// <summary>Where inside a slice the fog is sampled; 0.5 is the middle.</summary>
    [FieldOffset(0x1C8)]
    [Source("menu 3A5820; 39F000")]
    public float VolumeSliceSampleOffset;

    [FieldOffset(0x1CC)]
    [Source("menu 3A5820")]
    public bool CullingBySceneDepth;

    [FieldOffset(0x1D0)]
    [Source("menu 3A5820")]
    public float CancelInScatteringRateFromSSR;

    [FieldOffset(0x1D4)]
    [Source("menu 3A5820")]
    public float FixedDensity;

    [FieldOffset(0x1D8)]
    [Source("menu 3A5820")]
    public float ScatteringG;

    [FieldOffset(0x1DC)]
    [Source("menu 3A5820")]
    public float LocalLightScale;

    [FieldOffset(0x1E0)]
    [Source("menu 3A5820")]
    public float LocalLightDistScale;

    /// <summary>How fast the height fog changes with height. Negative values turn it upside down.</summary>
    [FieldOffset(0x1E4)]
    [Source("menu 3A5820; 39F000 turns the height plane over when it is negative")]
    public float HeightFogDistribution;

    /// <summary>Height the height fog is measured from.</summary>
    [FieldOffset(0x1E8)]
    [Source("menu 3A5820; 39F000 takes it off the camera's height")]
    public float HeightFogOffset;

    [FieldOffset(0x1EC)]
    [Source("menu 3A5820")]
    public float HeightFogDensityScale;

    [FieldOffset(0x1F0)]
    [Source("menu 3A5820, a field of three numbers")]
    public fixed float AbsorptionScale[3];

    /// <summary>Colour in 8-bit parts.</summary>
    [FieldOffset(0x1FC)]
    [Source("menu 3A5820, a colour field; 39E9E0 starts it as white")]
    public uint SkyColor;

    [FieldOffset(0x200)]
    [Source("3A15B0 stores the scale that belongs to SkyColor; 39E9E0 starts it at 1")]
    public float SkyColorScale;

    [FieldOffset(0x204)]
    [Source("menu 3A5820, \"HeightAtten\" under \"SkyLight\"")]
    public float SkyLightHeightAtten;

    [FieldOffset(0x208)]
    [Source("menu 3A5820, \"StartDist\" under \"SkyLight\"")]
    public float SkyLightStartDist;

    /// <summary>Light bank of the sun in the settings blended from.</summary>
    [FieldOffset(0x210)]
    [Source("menu 3A5820, \"LightBankId\" under \"DirLight\"; 169080 finds the light with it")]
    public uint FromLightBankId;

    /// <summary>Light in FromLightBankId.</summary>
    [FieldOffset(0x214)]
    [Source("menu 3A5820, \"LightId\" under \"DirLight\"; 169080 finds the light with it")]
    public uint FromLightId;

    /// <summary>Light bank of the sun in the settings blended to.</summary>
    [FieldOffset(0x218)]
    [Source("3A15B0 copies it from the settings; 169080 finds the second light with it")]
    public uint ToLightBankId;

    /// <summary>Light in ToLightBankId.</summary>
    [FieldOffset(0x21C)]
    [Source("3A15B0 copies it from the settings; 169080 finds the second light with it")]
    public uint ToLightId;

    /// <summary>0 is the from light, 1 the to light.</summary>
    [FieldOffset(0x220)]
    [Source("3A15B0 copies it from the settings; 169080 takes the from light alone at 0 and mixes the two otherwise")]
    public float LightBlend;

    /// <summary>Colour in 8-bit parts.</summary>
    [FieldOffset(0x228)]
    [Source("menu 3A5820, a colour field")]
    public uint DirectColor;

    [FieldOffset(0x22C)]
    [Source("3A15B0 stores the scale that belongs to DirectColor; 39E9E0 starts it at 1")]
    public float DirectColorScale;

    /// <summary>Colour in 8-bit parts.</summary>
    [FieldOffset(0x230)]
    [Source("menu 3A5820, a colour field")]
    public uint OppositeColor;

    [FieldOffset(0x234)]
    [Source("3A15B0 stores the scale that belongs to OppositeColor; 39E9E0 starts it at 1")]
    public float OppositeColorScale;

    [FieldOffset(0x238)]
    [Source("menu 3A5820, \"HeightAtten\" after \"OppositeColor\"")]
    public float OppositeHeightAtten;

    [FieldOffset(0x23C)]
    [Source("menu 3A5820, \"StartDist\" after \"OppositeColor\"")]
    public float OppositeStartDist;

    [FieldOffset(0x240)]
    [Source("menu 3A5820")]
    public int ShadowSampleCount;

    [FieldOffset(0x244)]
    [Source("menu 3A5820")]
    public float ShadowDither;

    [FieldOffset(0x248)]
    [Source("menu 3A5820")]
    public float AngleClip;

    /// <summary>Mixes the shadow with that of the last frame.</summary>
    [FieldOffset(0x24C)]
    [Source("menu 3A5820; 39F000")]
    public bool EnableReproj;

    [FieldOffset(0x24E)]
    [Source("menu 3A5820")]
    public bool EnableSampleRotation;

    [FieldOffset(0x250)]
    [Source("menu 3A5820")]
    public int JitterCount;

    [FieldOffset(0x254)]
    [Source("menu 3A5820")]
    public float JitterXYSize;

    [FieldOffset(0x258)]
    [Source("menu 3A5820")]
    public float FeedbackWeight;

    [FieldOffset(0x260)]
    [Source("menu 3A5820, under \"Config\"")]
    public int SampleCount;

    [FieldOffset(0x264)]
    [Source("menu 3A5820, under \"Config\"")]
    public float Dither;

    /// <summary>Debug switch: a local light is only calculated for the depth slices it reaches.</summary>
    [FieldOffset(0x2A8)]
    [Source("menu 3A5820, under \"Debug\"; 3A3BB0 then works out which depth slices a light reaches; the constructor sets 1")]
    public bool LightOpt;

    /// <summary>Debug switch: a further cut of the part of the grid a local light is calculated for.</summary>
    [FieldOffset(0x2A9)]
    [Source("menu 3A5820, under \"Debug\"; 3A3BB0 tests it")]
    public bool LightOpt2;

    /// <summary>The textures are checked and made again in the next frame.</summary>
    [FieldOffset(0x2AA)]
    [Source("13DD90 sets it after the fog was set up anew; 39F000 then calls 3A2BE0 and clears it")]
    public bool AreTexturesOutdated;

    /// <summary>Local lights drawn into the fog this frame.</summary>
    [FieldOffset(0x2AC)]
    [Source("menu 3A5820 \"Draw Local Light Count\"; 39F000 clears it and adds the lights of the frame")]
    public int DrawLocalLightCount;

    /// <summary>Shader thread groups started for the local lights this frame.</summary>
    [FieldOffset(0x2B0)]
    [Source("menu 3A5820 \"Local Light Dispatch Thread Count\"; 39F000 clears it, 3A20E0 adds to it")]
    public int LocalLightDispatchCount;
}
