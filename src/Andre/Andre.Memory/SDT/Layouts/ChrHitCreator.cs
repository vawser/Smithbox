using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldNvmManagerImp points to at 0x1D98. It has no vtable, so the game doesn't tell its name. Debug tool that makes collision for characters from the navmesh.</summary>
[GameClass("NS_SPRJ::SprjWorldNvmManagerImp+1D98", Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct ChrHitCreator
{
    [FieldOffset(0x0)]
    [Source("constructor 1036A50, vector allocator")]
    public nint BodyIdsAllocator;

    /// <summary>Havok body IDs of the collision it made, 4 bytes each.</summary>
    [FieldOffset(0x8)]
    [Source("103C340 and 1039960 give the list to the Destroy of the physics world")]
    public nint BodyIds;

    [FieldOffset(0x10)]
    [Source("end of the same vector")]
    public nint BodyIdsEnd;

    [FieldOffset(0x18)]
    [Source("constructor 1036A50 clears it as the last part of the vector")]
    public nint BodyIdsCapacityEnd;

    /// <summary>Tells which navmesh part to use.</summary>
    [FieldOffset(0x20)]
    [Source("1038F50 stores StandingFace of the manager in it, 103C340 takes the part from it")]
    public StandingNavimeshFace* StandingFace;

    /// <summary>What the menu does next: 0 all parts of the block, 1 only the current part, 2 add the current part, 3 remove the collision.</summary>
    [FieldOffset(0x28)]
    [Source("menu 103C340 changes it from 0 to 3, 103C8E0 shows its name")]
    public int SelectedAction;

    /// <summary>Action to carry out, -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("103C340 copies SelectedAction here, carries it out and sets -1")]
    public int RequestedAction;

    [FieldOffset(0x30)]
    [Source("debug menu text Debug Draw Chr Hit from nvm; 1038BE0 draws the bodies while it is set")]
    public bool DrawsBodies;
}
