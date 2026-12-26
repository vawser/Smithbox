using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjMsbParts. One part of a map (MSB), or a part made up by the game with its own copy of the data</summary>
[GameClass("NS_SPRJ::SprjMsbParts", Vtable = 0x2B95130, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct SprjMsbParts
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The map file the part comes from; null for a part made by the game.</summary>
    [FieldOffset(0x8)]
    [Source("10A6E60 stores its argument")]
    public MsbResCap* Msb;

    /// <summary>The part's entry in the map file, or the own data block.</summary>
    [FieldOffset(0x18)]
    [Source("10A6E60 stores the entry of the file, 10A6F40 its own copy; the getters read the part through it")]
    public nint PartData;

    /// <summary>Pose entry that belongs to the part; null for most.</summary>
    [FieldOffset(0x20)]
    [Source("10A6E60 asks 1095190 for the pose entry of the part")]
    public nint PartPose;

    /// <summary>The part's model in the map file.</summary>
    [FieldOffset(0x28)]
    [Source("10A6E60 stores the model entry the part names")]
    public nint ModelData;

    /// <summary>The part's own data when it is not from a map file.</summary>
    [FieldOffset(0x30)]
    [Source("the constructors set null, 10A89B0 frees it and the texts in it")]
    public nint OwnPartData;

    /// <summary>The own model data when the part is not from a map file.</summary>
    [FieldOffset(0x38)]
    [Source("the constructors set null, 10A89B0 frees it")]
    public nint OwnModelData;

    /// <summary>Layer value of the part from the map file.</summary>
    [FieldOffset(0x40)]
    [Source("10A6E60 fills it from the layer value of the part (+48 of the MSB part) with C435E0")]
    public uint MapStudioLayer;
}
