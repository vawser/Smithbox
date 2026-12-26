using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldNvmManagerImp points to at 0x1DD8. It has no vtable, so the game doesn't tell its name. Names one face of the navmesh.</summary>
[GameClass("NS_SPRJ::SprjWorldNvmManagerImp+1DD8", Size = 0x8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct NavimeshFaceId
{
    /// <summary>Number of the loaded navmesh part, -1 for none.</summary>
    [FieldOffset(0x0)]
    [Source("103E3E0 finds the part by it with 1039FD0")]
    public int NavimeshId;

    /// <summary>Face in that part.</summary>
    [FieldOffset(0x4)]
    [Source("103E3E0 gives it with NavimeshId to 102B470")]
    public int FaceIndex;
}
