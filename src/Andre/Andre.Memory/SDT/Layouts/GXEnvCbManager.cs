using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXEnvCbManager</summary>
[GameClass("GXSR::GXEnvCbManager", Vtable = 0x3248010, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct GXEnvCbManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Fog and light set blocks asked for this frame, one list per thread.</summary>
    [FieldOffset(0x8)]
    [Source("1F3860 makes 8 arrays of 225 entries of 38h bytes; 1F3F30 adds to the one of the calling thread; 1F39F0 frees them")]
    public fixed ulong RequestLists[8];

    /// <summary>Number of entries in each of the lists.</summary>
    [FieldOffset(0x48)]
    [Source("1F3F30 raises the one of the calling thread; cleared by 1F3860")]
    public fixed uint RequestCounts[8];

    /// <summary>Values to be copied to LightConstantBuffer.</summary>
    [FieldOffset(0x68)]
    [Source("1F3860 makes it for 225 blocks of 120h bytes; 1F3B20 fills it from the light sets of each request when no memory of the frame is used")]
    public nint LightBlocks;

    /// <summary>Values to be copied to FogConstantBuffer.</summary>
    [FieldOffset(0x70)]
    [Source("1F3860 makes it for 225 blocks of 60h bytes; 1F3B20 fills it from the fog values of each request when no memory of the frame is used")]
    public nint FogBlocks;

    /// <summary>Constant buffer with one block of light set values for each different request.</summary>
    [FieldOffset(0x78)]
    [Source("1F3860 makes it for 225 blocks of 120h bytes; 1F3B20 copies the blended light sets to it")]
    public nint LightConstantBuffer;

    /// <summary>Constant buffer with one block of fog values for each different request.</summary>
    [FieldOffset(0x80)]
    [Source("1F3860 makes it for 225 blocks of 60h bytes; 1F3B20 copies the blended fog values to it")]
    public nint FogConstantBuffer;

    /// <summary>Requests of all threads without doubles.</summary>
    [FieldOffset(0x88)]
    [Source("1F40B0 copies every request to it that is not in it yet; room for 225")]
    public nint MergedRequests;

    /// <summary>Pointers to the merged requests.</summary>
    [FieldOffset(0x90)]
    [Source("1F40B0 stores the address of each entry of MergedRequests here and sorts them")]
    public nint MergedRequestPointers;

    [FieldOffset(0x98)]
    [Source("1F40B0 stores how many requests are left after merging; 1F3B20 does nothing when it is 0")]
    public int MergedRequestCount;

    [FieldOffset(0xA0)]
    [Source("1F3B20 takes the light sets from +28 and the fog from +30 of it, where 188480 stores them in this class")]
    public GXEnvironmentManager* EnvironmentManager;

    [FieldOffset(0xA8)]
    [Source("1F3860 makes every list with it, 1F39F0 frees them with it")]
    public nint Allocator;
}
