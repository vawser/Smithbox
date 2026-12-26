using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSWireActionModule. Path check of the grappling hook</summary>
[GameClass("NS_SPRJ::CSWireActionModule", Vtable = 0x2A90870, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct CSWireActionModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Something is in the way of the flight.</summary>
    [FieldOffset(0x10)]
    [Source("BEBCB0 sets it when the sweep along the path has hit something (BEBF60); HKS env 3000 CanShootWire tests it (9F3030)")]
    public bool IsPathBlocked;

    /// <summary>A flight checked a moment ago may still be used although the path is blocked.</summary>
    [FieldOffset(0x11)]
    [Source("BEBCB0 asks BB14A0 whether an earlier checked flight still counts; HKS env 3000 tests it")]
    public bool HasUsablePath;

    /// <summary>Size of the sphere that is swept along the path, in metres.</summary>
    [FieldOffset(0x14)]
    [Source("BEBCB0 sweeps with it")]
    public float SphereCastRadius;

    /// <summary>Debug: draws the path.</summary>
    [FieldOffset(0x18)]
    [Source("debug text \"ワイヤー軌道を描画するかどうか\" (BECCD0)")]
    public bool ShowOrbit;

    /// <summary>Looks for obstacles on the path.</summary>
    [FieldOffset(0x19)]
    [Source("debug text \"ワイヤー軌道上の障害物判定\" (BECCD0)")]
    public bool ChecksObstacles;

    /// <summary>Debug: draws the sweeps.</summary>
    [FieldOffset(0x1A)]
    [Source("debug text \"シェイプ/スフィアキャストを描画するか\" (BECCD0)")]
    public bool ShowSphereCasts;

    /// <summary>Debug: draws the points where the path is blocked; 0 off.</summary>
    [FieldOffset(0x1B)]
    [Source("debug text \"障害物との接触点を表示\" (BECCD0); BEC530 draws 1 and 2 differently")]
    public byte ShowContacts;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSWireActionModule+30.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSWireActionModule+60.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSWireActionModule+80.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSWireActionModule+A0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSWireActionModule+D0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSWireActionModule+F0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSWireActionModule+110.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSWireActionModule+140.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::CSWireActionModule+160.</summary>
    [FieldOffset(0x158)]
    public ulong Unk_158;
}
