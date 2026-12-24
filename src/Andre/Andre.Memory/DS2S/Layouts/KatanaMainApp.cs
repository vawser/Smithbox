using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>KatanaMainApp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("KatanaMainApp", Vtable = 0x10DB028)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x378)]
public unsafe struct KatanaMainApp
{
    [FieldOffset(0x0)]
    public MainApp Base;

    [FieldOffset(0x330)]
    public KatanaMainApp_330* Unk_330;

    [FieldOffset(0x338)]
    public SceneManager* SceneManager;

    [FieldOffset(0x340)]
    public GXDrawSceneManager* GXDrawSceneManager;

    [FieldOffset(0x348)]
    public KatanaDrawSystem* KatanaDrawSystem;

    [FieldOffset(0x350)]
    public FeRenderSystem* FeRenderSystem;

    [FieldOffset(0x358)]
    public KatanaMainApp_358* Unk_358;

    [FieldOffset(0x360)]
    public KatanaMainApp_360* Unk_360;

    [FieldOffset(0x368)]
    public AppFileChunkManager* AppFileChunkManager;

    [FieldOffset(0x370)]
    public Memory* Memory;
}
