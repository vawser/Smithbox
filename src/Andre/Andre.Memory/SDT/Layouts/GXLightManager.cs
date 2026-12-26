using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXLightManager. Point and spot lights placed in the maps and made by effects.</summary>
[GameClass("GXSR::GXLightManager", Vtable = 0x323CE08, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXLightManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("constructor 152D00 stores its argument; 153510 makes lights with it")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("constructor 152D00 stores the allocator as the head of the vector at +20")]
    public nint LightsAllocator;

    /// <summary>Lights drawn one by one.</summary>
    [FieldOffset(0x20)]
    [Source("153190 adds a light whose IsVolumeDirectLight is 0; 1563B0 looks a light up by number here first")]
    public nint LightsBegin;

    [FieldOffset(0x28)]
    [Source("153190 adds at the end (157590)")]
    public nint LightsEnd;

    [FieldOffset(0x30)]
    [Source("157590 grows the vector when the end reaches it")]
    public nint LightsCapacityEnd;

    [FieldOffset(0x38)]
    [Source("constructor 152D00 stores the allocator as the head of the vector at +40")]
    public nint VolumeLightsAllocator;

    /// <summary>Lights whose direct light is part of the irradiance volumes.</summary>
    [FieldOffset(0x40)]
    [Source("153190 adds a light whose IsVolumeDirectLight is set; 1563B0 looks a light up by number here as well")]
    public nint VolumeLightsBegin;

    [FieldOffset(0x48)]
    [Source("153190 adds at the end (157590)")]
    public nint VolumeLightsEnd;

    [FieldOffset(0x50)]
    [Source("157590 grows the vector when the end reaches it")]
    public nint VolumeLightsCapacityEnd;

    [FieldOffset(0x58)]
    [Source("153190 and 153360 take it around the change of the two lists")]
    public DLPlainSpinLock LightsLock;

    /// <summary>Not named yet. Seen: set to -1.</summary>
    [FieldOffset(0x68)]
    public uint Unk_68;

    /// <summary>Not named yet. Seen: address passed as rcx to 2D4E60; address passed as rcx to 2D4EF0; set to argument rdx.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0xB0)]
    [Source("constructor 152D00 stores the allocator as the head of the vector at +B8; 152EF0 frees the vector with it")]
    public nint RemoveListenersAllocator;

    /// <summary>Objects told when a light goes away.</summary>
    [FieldOffset(0xB8)]
    [Source("153360 tells every entry the number of the light it starts to remove")]
    public nint RemoveListenersBegin;

    [FieldOffset(0xC0)]
    [Source("end of the vector at +B8 (153360)")]
    public nint RemoveListenersEnd;

    [FieldOffset(0xC8)]
    [Source("third pointer of the vector at +B8, cleared by 152D00")]
    public nint RemoveListenersCapacityEnd;

    [FieldOffset(0xD0)]
    [Source("debug menu 156410 lists it as \"Generate Position\"; 156A50 makes a light there")]
    public Vector3 DebugPosition;

    [FieldOffset(0xDC)]
    [Source("debug menu 156410 lists it as \"Generate GUID\"; 156A50 writes it into the name of the light it makes")]
    public int DebugLightNumber;

    /// <summary>Place of the camera, for lights made in front of it from the debug menu.</summary>
    [FieldOffset(0xE0)]
    [Source("107B640 copies the world matrix of the renderer's camera each frame")]
    public Matrix4x4 CameraMatrix;

    /// <summary>Distance in front of the camera at which the debug menu puts a light.</summary>
    [FieldOffset(0x120)]
    [Source("debug menu 156410 lists it as \"Camera Forward Distance\"; starts at 5 (152D00)")]
    public float DebugCameraDistance;

    /// <summary>Seconds a light from the debug menu takes to fade in.</summary>
    [FieldOffset(0x124)]
    [Source("debug menu 156410 lists it as \"Fade Time\"; 157570 gives it to the lights it makes; starts at 1")]
    public float DebugFadeTime;

    [FieldOffset(0x128)]
    [Source("debug menu 156410 lists it as \"Shadow Cache\"; 156A50 gives it to the light it makes")]
    public bool DebugShadowCache;

    /// <summary>Number of lights made from the debug menu.</summary>
    [FieldOffset(0x130)]
    [Source("156A50, 156C70, 156EE0 and 157110 raise it for each light they make; 152D00 clears it")]
    public int DebugGeneratedCount;
}
