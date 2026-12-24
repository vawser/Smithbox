using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldChrManImp</summary>
[GameClass("NS_SPRJ::WorldChrManImp", Vtable = 0x2A30058, Size = 0x36F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x36F0)]
public unsafe struct WorldChrMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x88)]
    [Source("SpEffect give trace")]
    public PlayerIns* MainPlayer;

    [FieldOffset(0x98)]
    public byte Unk_98;

    [FieldOffset(0x99)]
    public byte Unk_99;

    [FieldOffset(0x9A)]
    public byte Unk_9A;

    [FieldOffset(0xA0)]
    public Vector4 Unk_A0;

    [FieldOffset(0xB0)]
    public Vector4 Unk_B0;

    [FieldOffset(0xC0)]
    public uint Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0x1C8)]
    public int Unk_1C8;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    [FieldOffset(0x1D8)]
    public uint Unk_1D8;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    [FieldOffset(0x630)]
    public WorldChrMan_630* Unk_630;

    [FieldOffset(0x638)]
    public ulong Unk_638;

    [FieldOffset(0x640)]
    public ulong Unk_640;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x648)]
    public nint DLPlainLightMutex;

    [FieldOffset(0x67C)]
    public uint Unk_67C;

    [FieldOffset(0x3110)]
    public ulong Unk_3110;

    [FieldOffset(0x3118)]
    public uint Unk_3118;

    [FieldOffset(0x311C)]
    public uint Unk_311C;

    [FieldOffset(0x3120)]
    public uint Unk_3120;

    [FieldOffset(0x3128)]
    public ulong Unk_3128;

    [FieldOffset(0x3130)]
    public WorldChrManDbgImp* WorldChrManDbgImp;

    [FieldOffset(0x3138)]
    public WorldChrManDbgImp* WorldChrManDbgImp_3138;

    [FieldOffset(0x3140)]
    public WorldChrManDbgImp* WorldChrManDbgImp_3140;

    [FieldOffset(0x3148)]
    public CSDebugChrCreator* DebugChrCreator;

    [FieldOffset(0x3150)]
    public CSDebugChrPerfChecker* DebugChrPerfChecker;

    [FieldOffset(0x3158)]
    public ulong Unk_3158;

    [FieldOffset(0x3160)]
    public ulong Unk_3160;

    [FieldOffset(0x3168)]
    public ulong Unk_3168;

    [FieldOffset(0x3170)]
    public float Unk_3170;

    [FieldOffset(0x3174)]
    public byte Unk_3174;

    [FieldOffset(0x3178)]
    public float Unk_3178;

    [FieldOffset(0x317C)]
    public ushort Unk_317C;

    [FieldOffset(0x3180)]
    public ulong Unk_3180;

    [FieldOffset(0x3188)]
    public WorldChrManDbgImp* WorldChrManDbgImp_3188;

    [FieldOffset(0x3190)]
    public WorldChrManDbgImp* WorldChrManDbgImp_3190;

    [FieldOffset(0x3198)]
    public WorldChrManDbgImp* WorldChrManDbgImp_3198;

    [FieldOffset(0x32D0)]
    public ChrCam* ChrCam;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x32D8)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan;

    [FieldOffset(0x32F8)]
    public WorldChrMan* Unk_32F8;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3308)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3308;

    [FieldOffset(0x3328)]
    public WorldChrMan* Unk_3328;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3338)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3338;

    [FieldOffset(0x3358)]
    public WorldChrMan* Unk_3358;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3368)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3368;

    [FieldOffset(0x3388)]
    public WorldChrMan* Unk_3388;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3398)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3398;

    [FieldOffset(0x33B8)]
    public WorldChrMan* Unk_33B8;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x33C8)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_33C8;

    [FieldOffset(0x33E8)]
    public WorldChrMan* Unk_33E8;

    [FieldOffset(0x33F8)]
    public SprjEzVoidTask_SprjEzRabbitNoUpdateTask EzVoidTask_SprjEzRabbitNoUpdateTask;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3428)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3428;

    [FieldOffset(0x3448)]
    public WorldChrMan* Unk_3448;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3458)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3458;

    [FieldOffset(0x3478)]
    public WorldChrMan* Unk_3478;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3488)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3488;

    [FieldOffset(0x34A8)]
    public WorldChrMan* Unk_34A8;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x34B8)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_34B8;

    [FieldOffset(0x34D8)]
    public WorldChrMan* Unk_34D8;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x34E8)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_34E8;

    [FieldOffset(0x3508)]
    public WorldChrMan* Unk_3508;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3518)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3518;

    [FieldOffset(0x3538)]
    public WorldChrMan* Unk_3538;

    [FieldOffset(0x354C)]
    public byte Unk_354C;

    [FieldOffset(0x3550)]
    public uint Unk_3550;

    [FieldOffset(0x3558)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask;

    [FieldOffset(0x3580)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_3580;

    [FieldOffset(0x35A8)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_35A8;

    [FieldOffset(0x35D0)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_35D0;

    [FieldOffset(0x35F8)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_35F8;

    [FieldOffset(0x3620)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_3620;

    [FieldOffset(0x3648)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_3648;

    [FieldOffset(0x3670)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_3670;

    [FieldOffset(0x3698)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_3698;

    [FieldOffset(0x36C0)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_36C0;
}
