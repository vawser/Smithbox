using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::WorldChrManImp</summary>
[GameClass("NS_SPRJ::WorldChrManImp", Vtable = 0x285AF40, Size = 0x3580)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3580)]
public unsafe struct WorldChrMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x80)]
    [Source("SpEffect give trace")]
    public PlayerIns* MainPlayer;

    [FieldOffset(0x88)]
    public ReplayGhostIns* ReplayGhostIns;

    [FieldOffset(0x90)]
    public byte Unk_90;

    [FieldOffset(0x91)]
    public byte Unk_91;

    [FieldOffset(0x92)]
    public byte Unk_92;

    [FieldOffset(0x98)]
    public int Unk_98;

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

    [FieldOffset(0x648)]
    public WorldChrMan_648* Unk_648;

    [FieldOffset(0x650)]
    public CSChrThread* ChrThread;

    [FieldOffset(0x65C)]
    public uint Unk_65C;

    [FieldOffset(0x1A0C)]
    public byte Unk_1A0C;

    [FieldOffset(0x1FA0)]
    public ulong Unk_1FA0;

    [FieldOffset(0x2FE0)]
    public ulong Unk_2FE0;

    [FieldOffset(0x2FF0)]
    public uint Unk_2FF0;

    [FieldOffset(0x2FF8)]
    public WorldChrManDbgImp* WorldChrManDbgImp;

    [FieldOffset(0x3000)]
    public WorldChrManDbgImp* WorldChrManDbgImp_3000;

    [FieldOffset(0x3008)]
    public WorldChrManDbgImp* WorldChrManDbgImp_3008;

    [FieldOffset(0x3010)]
    public ulong Unk_3010;

    [FieldOffset(0x3018)]
    public WorldChrMan_3018* Unk_3018;

    [FieldOffset(0x3020)]
    public WorldChrMan_3020* Unk_3020;

    [FieldOffset(0x3028)]
    public ulong Unk_3028;

    [FieldOffset(0x3030)]
    public ulong Unk_3030;

    [FieldOffset(0x3038)]
    public ulong Unk_3038;

    [FieldOffset(0x3040)]
    public float Unk_3040;

    [FieldOffset(0x3044)]
    public byte Unk_3044;

    [FieldOffset(0x3048)]
    public float Unk_3048;

    [FieldOffset(0x304C)]
    public ushort Unk_304C;

    [FieldOffset(0x3050)]
    public WorldChrManDbgImp* WorldChrManDbgImp_3050;

    [FieldOffset(0x3058)]
    public WorldChrManDbgImp* WorldChrManDbgImp_3058;

    [FieldOffset(0x3060)]
    public WorldChrManDbgImp* WorldChrManDbgImp_3060;

    [FieldOffset(0x3068)]
    public ulong Unk_3068;

    [FieldOffset(0x31A0)]
    public ChrCam* ChrCam;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x31A8)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan;

    [FieldOffset(0x31C8)]
    public WorldChrMan* Unk_31C8;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x31D8)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_31D8;

    [FieldOffset(0x31F8)]
    public WorldChrMan* Unk_31F8;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3208)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3208;

    [FieldOffset(0x3228)]
    public WorldChrMan* Unk_3228;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3238)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3238;

    [FieldOffset(0x3258)]
    public WorldChrMan* Unk_3258;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3268)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3268;

    [FieldOffset(0x3288)]
    public WorldChrMan* Unk_3288;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3298)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3298;

    [FieldOffset(0x32B8)]
    public WorldChrMan* Unk_32B8;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x32C8)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_32C8;

    [FieldOffset(0x32E8)]
    public WorldChrMan* Unk_32E8;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x32F8)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_32F8;

    [FieldOffset(0x3318)]
    public WorldChrMan* Unk_3318;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3328)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3328;

    [FieldOffset(0x3348)]
    public WorldChrMan* Unk_3348;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3358)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3358;

    [FieldOffset(0x3378)]
    public WorldChrMan* Unk_3378;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x3388)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_3388;

    [FieldOffset(0x33A8)]
    public WorldChrMan* Unk_33A8;

    /// <summary>vtable of an embedded NS_SPRJ::SprjEzUpdateTask&lt;NS_SPRJ::SprjEzRabbitTask,NS_SPRJ::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x33B8)]
    public nint EzUpdateTask_SprjEzRabbitTask_WorldChrMan_33B8;

    [FieldOffset(0x33D8)]
    public WorldChrMan* Unk_33D8;

    [FieldOffset(0x33F0)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask;

    [FieldOffset(0x3418)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_3418;

    [FieldOffset(0x3440)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_3440;

    [FieldOffset(0x3468)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_3468;

    [FieldOffset(0x3490)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_3490;

    [FieldOffset(0x34B8)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_34B8;

    [FieldOffset(0x34E0)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_34E0;

    [FieldOffset(0x3508)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_3508;

    [FieldOffset(0x3530)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_3530;

    [FieldOffset(0x3558)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask_3558;
}
