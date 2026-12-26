using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjClothImp. Updates the cloth of the characters and decides whose cloth is worked out fully</summary>
[GameClass("NS_SPRJ::SprjClothImp", Vtable = 0x2B80DF8, Size = 0x78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct SprjClothImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Moves the vertices of the cloth meshes</summary>
    [FieldOffset(0x8)]
    [Source("constructor 10450C0 makes it with 10494D0")]
    public SprjClothVertexUpdate* VertexUpdate;

    /// <summary>Allocator of the list of bodies waiting to be added or removed</summary>
    [FieldOffset(0x10)]
    [Source("1045590 passes it as the head of the list to 1046750")]
    public nint PendingBodiesAllocator;

    /// <summary>Start of the list of physics bodies the cloth is about to be told of, 8 bytes each: body ID, then 1 to add the body and 0 to take it out</summary>
    [FieldOffset(0x18)]
    [Source("1045F10 walks the list: for 1 in the byte at 4 it adds the body with 2609100, for 0 it takes it out with 26090D0; 1045590 writes 1 and 10459B0 writes 0")]
    public nint PendingBodiesBegin;

    /// <summary>End of the list of waiting bodies</summary>
    [FieldOffset(0x20)]
    [Source("1045590 and 10459B0 add an entry here, 1045F10 sets it back to the start")]
    public nint PendingBodiesEnd;

    /// <summary>End of the memory of the list of waiting bodies</summary>
    [FieldOffset(0x28)]
    [Source("1045590 compares the end with it before it enlarges the list")]
    public nint PendingBodiesCapacityEnd;

    /// <summary>Seconds the cloth moves on in this frame</summary>
    [FieldOffset(0x38)]
    [Source("1045C40 picks it by FrameTimeMode; 9EF780 hands it out; 1/30 at the start")]
    public float FrameTime;

    /// <summary>Which time the cloth moves on by: 0 the time of the frame, 1 always 1/30 second, 2 always 1/60 second</summary>
    [FieldOffset(0x40)]
    [Source("1045C40 picks one of three times with it; the debug menu 1046400 sets it")]
    public int FrameTimeMode;

    /// <summary>Largest number of characters whose cloth is worked out at once</summary>
    [FieldOffset(0x44)]
    [Source("debug text in 1046400 says largest number of characters with updated cloth; A4C6C0 reads it; event command 2003[68] changes it and 1045B40 sets 10 again")]
    public int MaxUpdatedChrs;

    /// <summary>True to leave the cloth out for this frame</summary>
    [FieldOffset(0x48)]
    [Source("1045FF0 does not start the cloth step while it is set and 1045E30 then only clears it; A6D490 sets it")]
    public bool IsSkippingFrame;

    /// <summary>Debug switch: no cloth at all</summary>
    [FieldOffset(0x49)]
    [Source("debug text in 1046400 says disable all cloth instances; 1045960 and 1045990 return at once when it is set")]
    public bool IsClothDisabled;

    /// <summary>Debug switch: cloth does not touch the map. The map has to be loaded again for it to count.</summary>
    [FieldOffset(0x4A)]
    [Source("debug text in 1046400 says no hits with static bodies; 1045670 and 1045A90 return at once when it is set")]
    public bool IsStaticHitDisabled;

    /// <summary>True if cloth does not touch moving bodies. On in the released game. The map has to be loaded again for a change to count.</summary>
    [FieldOffset(0x4B)]
    [Source("debug text in 1046400 says no hits with moving bodies; 1045590 and 10459B0 return at once when it is set; constructor 10450C0 starts it at 1 and only the debug menu changes it")]
    public bool IsDynamicHitDisabled;

    /// <summary>Debug switch: colours the characters by how their cloth is updated</summary>
    [FieldOffset(0x4C)]
    [Source("debug text in 1046400 says show which updates are left out, with a colour for each kind; 9EB0A0 reads it")]
    public bool IsUpdateKindDrawn;

    /// <summary>How many updates a character can miss before its cloth is put in place anew</summary>
    [FieldOffset(0x50)]
    [Source("debug text in 1046400 says number of updates out of the drawn range after which the cloth has to warp; A01970 counts up to it and 9F51A0 warps the cloth")]
    public int WarpSkipCount;

    /// <summary>Metres added to the distance of dead characters, so that living ones come first</summary>
    [FieldOffset(0x54)]
    [Source("debug text in 1046400 says cloth priority offset of dead bodies in metres; A48FC0 adds it to the distance of a dead character")]
    public float DeadChrPriorityOffset;

    /// <summary>Distance in metres up to which cloth is worked out</summary>
    [FieldOffset(0x58)]
    [Source("debug text in 1046400 says distance in which cloth is updated; A4C6C0 compares its square")]
    public float UpdateDistance;

    /// <summary>Characters whose cloth was not updated in this frame</summary>
    [FieldOffset(0x5C)]
    [Source("1045810 counts it; debug text in 10462A0 prints it as NoUpdate")]
    public int NoUpdateCount;

    /// <summary>Characters out of sight in this frame</summary>
    [FieldOffset(0x60)]
    [Source("1045810 counts it; debug text in 10462A0 prints it as Invisible")]
    public int InvisibleCount;

    /// <summary>Characters whose cloth only followed the skin animation in this frame</summary>
    [FieldOffset(0x64)]
    [Source("1045810 counts it; debug text in 10462A0 prints it as SkinAnim")]
    public int SkinAnimCount;

    /// <summary>Characters whose cloth only had its position updated in this frame</summary>
    [FieldOffset(0x68)]
    [Source("1045810 counts it; debug text in 10462A0 prints it as OnlyPos")]
    public int OnlyPositionCount;

    /// <summary>Characters whose cloth was fully updated in this frame</summary>
    [FieldOffset(0x6C)]
    [Source("1045810 counts it; debug text in 10462A0 prints it as Update")]
    public int UpdatedCount;

    /// <summary>Characters whose cloth is going over to the skin animation in this frame</summary>
    [FieldOffset(0x70)]
    [Source("1045810 counts it; debug text in 10462A0 prints it as ToSkin")]
    public int ToSkinCount;

    /// <summary>Characters whose cloth is at rest in this frame</summary>
    [FieldOffset(0x74)]
    [Source("1045810 counts it; debug text in 10462A0 prints it as Stable")]
    public int StableCount;
}
