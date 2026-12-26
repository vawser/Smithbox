using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSWorldSceneDrawParamManagerImp. Keeps the scene settings (GPARAM) of each map and blends to those of the map the player stands in</summary>
[GameClass("NS_SPRJ::CSWorldSceneDrawParamManagerImp", Vtable = 0x2B42A28, Size = 0x238)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x238)]
public unsafe struct CSWorldSceneDrawParamManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The object with the list of maps</summary>
    [FieldOffset(0x8)]
    [Source("constructor ED6950 stores its argument and reads the number of maps at 18 and the maps at 20 of it")]
    public nint MapListOwner;

    /// <summary>Number of maps at Maps</summary>
    [FieldOffset(0x10)]
    [Source("ED6950 copies it; ED6CA0 checks the map number against it")]
    public int MapCount;

    /// <summary>Memory of Maps, the same address</summary>
    [FieldOffset(0x18)]
    [Source("ED6950 stores the memory it allocated; the destructor ED6A20 frees it")]
    public nint MapsMemory;

    /// <summary>Settings of each map, 118 bytes (hex) each</summary>
    [FieldOffset(0x20)]
    [Source("ED6950 constructs an entry of 118h bytes per map; ED6CA0 finds one by its number")]
    public nint Maps;

    [FieldOffset(0x28)]
    public SprjFD4SceneDrawParam SceneDrawParam;

    /// <summary>Seconds over which the settings change, where the ground brings no time of its own</summary>
    [FieldOffset(0x230)]
    [Source("ED6F00 passes it to the blend of SceneDrawParam unless it is given the ground, whose own time 10A8150 it takes then; debug menu text ヒットインスタンスによるgparam切り替えの補間時間(秒) in ED7150; set to 3")]
    public float BlendTime;
}
