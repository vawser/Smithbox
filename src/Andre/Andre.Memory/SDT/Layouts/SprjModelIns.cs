using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjModelIns. A model in the world: its shape, place and drawing settings</summary>
[GameClass("NS_SPRJ::SprjModelIns", Vtable = 0x2B30E08, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct SprjModelIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public SprjFD4ModelItem* ModelItem;

    /// <summary>The drawable entity of the model; null until it is made</summary>
    [FieldOffset(0x18)]
    [Source("E8A570 lists it in the debug menu as DispEntity (F19660); E89210 frees it")]
    public nint DispEntity;

    [FieldOffset(0x20)]
    public SprjFD4LocationMtx44Entity* LocationMtx44Entity;

    /// <summary>vtable of an embedded NS_SPRJ::SprjFD4ModelDrawParam, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint ModelDrawParam;

    [FieldOffset(0x90)]
    public SprjEzUpdateTask_SprjEzRabbitTask_SprjModelIns EzUpdateTask_SprjEzRabbitTask_SprjModelIns;

    /// <summary>The cloth part of the model; null without cloth</summary>
    [FieldOffset(0xC0)]
    [Source("E89660 stores what 10457C0 makes; the destructor E89210 frees it with 1045880; E89890 copies the place of the model to it")]
    public SprjClothModelIns* ClothModel;

    /// <summary>True once after the model was put somewhere else, so that its cloth does not swing</summary>
    [FieldOffset(0xC8)]
    [Source("E89890 passes it to the cloth, whose previous place is then set to the new one, and clears it; 878010 and EB03E0 set it")]
    public bool IsClothMovedAtOnce;

    /// <summary>Its page in the debug menu</summary>
    [FieldOffset(0xD0)]
    [Source("E8A570 makes it with 25E2890")]
    public FD4DebugMenuItem* DebugMenu;
}
