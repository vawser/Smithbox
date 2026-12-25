using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkAiPhysicsProxyListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiPhysicsProxyListener", Vtable = 0x2B8A9F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSHkAiPhysicsProxyListener
{
    [FieldOffset(0x0)]
    public hkaiPhysicsWorldListener Base;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Makes the silhouettes of physics bodies for the navmesh</summary>
    [FieldOffset(0x98)]
    [Source("BFC6B0 creates it, BFC740 deletes it")]
    public CSHkAiSilhouetteGeneratorHelper* SilhouetteHelper;

    /// <summary>AI world the listener belongs to</summary>
    [FieldOffset(0xA0)]
    [Source("BFCEC0 passes it to BE2080, a function of the AI world")]
    public CSHkAiWorld* AiWorld;
}
