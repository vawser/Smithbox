using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrNavimeshCostEffectModule. Its size isn't known: the struct ends at the last field found. Marks the area around the character on the navmesh, so that AI paths avoid it</summary>
[GameClass("CS::CSChrNavimeshCostEffectModule", Vtable = 0x2C13548)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD4)]
public unsafe struct CSChrNavimeshCostEffectModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The marked area is known.</summary>
    [FieldOffset(0x10)]
    [Source("function 45EFD0 sets it once it has worked the area out and clears it when it can't; 45F940 does nothing without it")]
    public bool IsAreaValid;

    /// <summary>Vector along one side of the marked area.</summary>
    [FieldOffset(0x20)]
    [Source("function 45EFD0 stores it; 45F940 takes the size and direction of the area from it")]
    public Vector4 AreaSideX;

    /// <summary>Vector along the other side of the marked area.</summary>
    [FieldOffset(0x30)]
    [Source("function 45EFD0 stores it; 45F940 takes the size and direction of the area from it")]
    public Vector4 AreaSideZ;

    /// <summary>Middle of the marked area.</summary>
    [FieldOffset(0x40)]
    [Source("function 45EFD0 stores it; 45E590 moves it along when the character is shifted")]
    public Vector4 AreaCenter;

    /// <summary>Highest height of the marked area in metres.</summary>
    [FieldOffset(0x54)]
    [Source("45EFD0 stores the largest height of the character's marker points here and 45F940 takes AreaBottom from it for the height of the area; 45E590 adds the height the character is shifted by")]
    public float AreaTop;

    /// <summary>Lowest height of the marked area in metres.</summary>
    [FieldOffset(0x58)]
    [Source("45EFD0 stores the smallest height of the character's marker points here and 45F940 takes it from AreaTop for the height of the area; 45E590 adds the height the character is shifted by")]
    public float AreaBottom;

    /// <summary>Time in seconds until the area is worked out again.</summary>
    [FieldOffset(0x5C)]
    [Source("update 45E5E0 counts it down and works the area out again from 1 when it reaches 0")]
    public float RefreshTimer;

    /// <summary>The search for the faces in the area has begun.</summary>
    [FieldOffset(0x60)]
    [Source("update 45E5E0 sets it once the first navmesh face is asked for and clears it with each refresh")]
    public bool IsSearchStarted;

    /// <summary>All faces in the area were found.</summary>
    [FieldOffset(0x61)]
    [Source("update 45E5E0 sets it when no face is left in OpenFaces")]
    public bool IsSearchDone;

    /// <summary>The faces found are in use as MarkedFaces.</summary>
    [FieldOffset(0x62)]
    [Source("update 45E5E0 sets it after copying FoundFaces to MarkedFaces")]
    public bool IsResultCopied;

    /// <summary>A refresh of the marked faces is under way.</summary>
    [FieldOffset(0x63)]
    [Source("update 45E5E0 sets it with the start of a refresh and clears it at the end; 45D160 clears it")]
    public bool IsRefreshing;

    /// <summary>Allocator of the OpenFaces list.</summary>
    [FieldOffset(0x68)]
    [Source("DLMap (tree of faces): allocator at the start")]
    public nint OpenFacesAllocator;

    /// <summary>Head node of the faces whose neighbours are still to be looked at.</summary>
    [FieldOffset(0x70)]
    [Source("DLMap (tree of faces): update 45E5E0 goes through the nodes from here")]
    public nint OpenFacesHead;

    /// <summary>Number of faces in OpenFaces.</summary>
    [FieldOffset(0x78)]
    [Source("DLMap (tree of faces): update 45E5E0 ends the search when it is 0")]
    public ulong OpenFacesCount;

    /// <summary>Allocator of the FoundFaces list.</summary>
    [FieldOffset(0x80)]
    [Source("DLVector: allocator at the start")]
    public nint FoundFacesAllocator;

    /// <summary>First navmesh face the running search has found.</summary>
    [FieldOffset(0x88)]
    [Source("DLVector: update 45E5E0 adds a face that lies in the area; a refresh empties the list")]
    public nint FoundFacesBegin;

    /// <summary>Address after the last face in FoundFaces.</summary>
    [FieldOffset(0x90)]
    [Source("DLVector: end of the used entries")]
    public nint FoundFacesEnd;

    /// <summary>Address after the last face there is room for in FoundFaces.</summary>
    [FieldOffset(0x98)]
    [Source("DLVector: end of the buffer")]
    public nint FoundFacesCapacityEnd;

    /// <summary>Allocator of the MarkedFaces list.</summary>
    [FieldOffset(0xA0)]
    [Source("DLVector: allocator at the start")]
    public nint MarkedFacesAllocator;

    /// <summary>First navmesh face marked around the character.</summary>
    [FieldOffset(0xA8)]
    [Source("DLVector: update 45E5E0 copies FoundFaces here when the search is done")]
    public nint MarkedFacesBegin;

    /// <summary>Address after the last face in MarkedFaces.</summary>
    [FieldOffset(0xB0)]
    [Source("DLVector: end of the used entries")]
    public nint MarkedFacesEnd;

    /// <summary>Address after the last face there is room for in MarkedFaces.</summary>
    [FieldOffset(0xB8)]
    [Source("DLVector: end of the buffer")]
    public nint MarkedFacesCapacityEnd;

    /// <summary>The character marks nothing.</summary>
    [FieldOffset(0xC0)]
    [Source("function 45E5E0 sets it while a special effect with state info 354 is active")]
    public bool IsMarkingDisabled;

    /// <summary>SilhouetteGenerator is in the AI world.</summary>
    [FieldOffset(0xC2)]
    [Source("update 45E5E0 sets it after 45F940 has given the silhouette to the AI world and then doesn't do so again")]
    public bool IsSilhouettePlaced;

    /// <summary>Time in seconds until the mark is removed.</summary>
    [FieldOffset(0xC4)]
    [Source("function 45E5E0 counts it down from 1 while IsMarkingDisabled is set")]
    public float DisableTimer;

    /// <summary>
    /// Shape cut out of the navmesh.<br/>
    /// Points to a hkaiPointCloudSilhouetteGenerator<br/>
    /// </summary>
    [FieldOffset(0xC8)]
    [Source("constructor, handed to the AI world")]
    public nint SilhouetteGenerator;

    /// <summary>Way of marking used by the last update: 0 marked faces, 1 a silhouette, -1 none yet.</summary>
    [FieldOffset(0xD0)]
    [Source("update 45E5E0 stores the marking mode of the game here at its end and cleans up after the old mode when it changes")]
    public int LastMarkMode;
}
