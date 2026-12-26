using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::StageRend points to at 0x5E0. It has no vtable, so the game doesn't tell its name. Creates decals from DecalParam and keeps track of those that are visible.</summary>
[GameClass("NS_SPRJ::StageRend+5E0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4E8)]
public unsafe struct CSDecalManager
{
    [FieldOffset(0x0)]
    [Source("constructor F0B650 stores its first argument")]
    public GXWorld* World;

    /// <summary>Renderer's side of the decals.</summary>
    [FieldOffset(0x8)]
    [Source("constructor F0B650 takes it from the world")]
    public GXDecalManager* DecalManager;

    [FieldOffset(0x10)]
    [Source("constructor F0B650 stores its argument; 1079790 gives the camera of the stage renderer")]
    public SprjPersCam* Camera;

    /// <summary>Model that MainPlayerModel is filled from.</summary>
    [FieldOffset(0x18)]
    [Source("F0E3F0, called for the player A2C2B0, stores the player's model; A353E0 clears it")]
    public nint PlayerModelSource;

    /// <summary>Draw object of the main player's model.</summary>
    [FieldOffset(0x20)]
    [Source("constructor F0B650 makes it (150h bytes); F0E3F0 fills it from the player's model; F0CAE0 gives it to new decals")]
    public nint MainPlayerModel;

    [FieldOffset(0x28)]
    [Source("first member of the list DecalGroupsBegin; F0BB40 frees the list with it")]
    public nint DecalGroupsAllocator;

    /// <summary>Decals in the world, in groups.</summary>
    [FieldOffset(0x30)]
    [Source("F02A90 looks a decal up in the entries of 120h bytes and takes it out")]
    public nint DecalGroupsBegin;

    [FieldOffset(0x38)]
    [Source("end of the same list; F02910 goes up to it")]
    public nint DecalGroupsEnd;

    [FieldOffset(0x40)]
    [Source("third pointer of the same list, cleared by F0BB40")]
    public nint DecalGroupsCapacityEnd;

    [FieldOffset(0x50)]
    [Source("F03AF0 gives a finished entry back through it")]
    public nint AnimatedDecalsAllocator;

    /// <summary>Decals that change over time.</summary>
    [FieldOffset(0x58)]
    [Source("F03AF0 goes through the linked list each frame, adds the frame time and removes finished entries")]
    public nint AnimatedDecals;

    [FieldOffset(0x60)]
    [Source("F03AF0 lowers it for every entry it removes")]
    public long AnimatedDecalCount;

    [FieldOffset(0x70)]
    [Source("F0C7D0 takes new entries from it; F0D610 gives them back")]
    public nint PendingDecalsAllocator;

    /// <summary>Decals that wait for their delay to end.</summary>
    [FieldOffset(0x78)]
    [Source("F0C7D0 adds to the linked list; F0E4F0 counts the delays down each frame")]
    public nint PendingDecals;

    [FieldOffset(0x80)]
    [Source("F0C7D0 raises it for every entry added")]
    public long PendingDecalCount;

    /// <summary>In degrees.</summary>
    [FieldOffset(0x88)]
    [Source("debug menu F0CE60 lists it as the rotation of the debug decal")]
    public float DebugDecalRotation;

    /// <summary>In percent.</summary>
    [FieldOffset(0x8C)]
    [Source("debug menu F0CE60 lists it as the scale of the debug decal; starts at 100")]
    public float DebugDecalScale;

    /// <summary>Part of the id of the test decal.</summary>
    [FieldOffset(0x90)]
    [Source("debug menu F0CE60 lists it as the kind of blood; F10CF0 makes the first digit of the decal id from it")]
    public int DebugBloodType;

    /// <summary>Part of the id of the test decal.</summary>
    [FieldOffset(0x94)]
    [Source("debug menu F0CE60 lists it as \"origin - attached\"; F10CF0 makes the second digit of the decal id from it")]
    public int DebugDecalPlace;

    /// <summary>Part of the id of the test decal.</summary>
    [FieldOffset(0x98)]
    [Source("debug menu F0CE60 lists it as the amount; F10CF0 makes the third digit of the decal id from it")]
    public int DebugDecalAmount;

    /// <summary>Part of the id of the test decal.</summary>
    [FieldOffset(0x9C)]
    [Source("debug menu F0CE60 lists it as the direction; F10CF0 makes the fourth digit of the decal id from it")]
    public int DebugDecalDirection;

    /// <summary>Part of the id of the test decal.</summary>
    [FieldOffset(0xA0)]
    [Source("debug menu F0CE60 lists it as the kind of weapon; F10CF0 makes the fifth digit of the decal id from it")]
    public int DebugWeaponType;

    /// <summary>Part of the id of the test decal.</summary>
    [FieldOffset(0xA4)]
    [Source("debug menu F0CE60 lists it as reserve 0; F10CF0 makes the sixth digit of the decal id from it")]
    public int DebugDecalReserve0;

    /// <summary>Part of the id of the test decal.</summary>
    [FieldOffset(0xA8)]
    [Source("debug menu F0CE60 lists it as reserve 1; F10CF0 makes the seventh digit of the decal id from it")]
    public int DebugDecalReserve1;

    /// <summary>Part of the id of the test decal.</summary>
    [FieldOffset(0xAC)]
    [Source("debug menu F0CE60 lists it as the variation; F10CF0 makes the last digit of the decal id from it")]
    public int DebugDecalVariation;

    [FieldOffset(0xB9)]
    [Source("debug menu F0CE60 lists it as the switch that shows where decals are")]
    public bool ShowsDecalPositions;

    [FieldOffset(0xC0)]
    [Source("function F0CAE0 gives MainPlayerModel to a new decal only when it is set; starts at 1")]
    public bool HandsOverPlayerModel;

    /// <summary>New decals may be created.</summary>
    [FieldOffset(0xCC)]
    [Source("debug menu F0CE60 lists it as the switch that allows decals; starts at 1")]
    public bool DecalsEnabled;

    /// <summary>Paint targets are set up only when they are needed.</summary>
    [FieldOffset(0xCD)]
    [Source("constructor F0B650 fills it from the option \"Draw.Decal.PaintRenderTargetLazyInitialization\"; F0CC00 passes it on when a paint target is made")]
    public bool LazyRenderTargetInit;

    /// <summary>Lets the editor of decals that are saved with a map call the decal manager.</summary>
    [FieldOffset(0x4D8)]
    [Source("constructor F0B650 sets up the vtable of this class here and gives it to the part at 4F0")]
    public ICSPreMapDecalDataEditorImpl PreMapDecalAccess;
}
