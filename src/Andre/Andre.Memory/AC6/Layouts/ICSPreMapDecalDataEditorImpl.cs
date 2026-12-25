using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::DecalManager::ICSPreMapDecalDataEditorImpl. Its size isn't known: the struct ends at the last field found. Gives the editor of decals that are saved with a map access to the decal manager</summary>
[GameClass("CS::DecalManager::ICSPreMapDecalDataEditorImpl", Vtable = 0x3A73258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct ICSPreMapDecalDataEditorImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The decal manager the calls are passed to.</summary>
    [FieldOffset(0x8)]
    [Source("12BDDC0, the constructor of the decal manager, makes this object at 4F8 and stores the manager here; 12BEE40 passes its calls on")]
    public CSDecalManager* DecalManager;
}
