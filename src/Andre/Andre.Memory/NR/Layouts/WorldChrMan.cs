using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldChrManImp</summary>
[GameClass("CS::WorldChrManImp", Vtable = 0x2C1B930, Size = 0x17E50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x17E50)]
public unsafe struct WorldChrMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x1B8)] public ulong Unk_1B8;
    [FieldOffset(0x9910)] public ulong Unk_9910;
    [FieldOffset(0x9918)] public uint Unk_9918;
    [FieldOffset(0x9920)] public ulong Unk_9920;
    [FieldOffset(0x9928)] public uint Unk_9928;
    [FieldOffset(0x9930)] public ulong Unk_9930;
    [FieldOffset(0x9938)] public uint Unk_9938;
    [FieldOffset(0x9940)] public ulong Unk_9940;
    [FieldOffset(0x9948)] public ulong Unk_9948;
    [FieldOffset(0x9A38)] public uint Unk_9A38;
    [FieldOffset(0x9A40)] public ChrSet ChrSet;
    [FieldOffset(0x9A98)] public ChrSet ChrSet_9A98;
    [FieldOffset(0x9AF0)] public ChrSet ChrSet_9AF0;
    [FieldOffset(0x9B48)] public ChrSet ChrSet_9B48;
    [FieldOffset(0x9BA0)] public OpenFieldChrSet OpenFieldChrSet;
    [FieldOffset(0x16438)] public uint Unk_16438;
    [FieldOffset(0x16440)] public ulong Unk_16440;
    [FieldOffset(0x16448)] public uint Unk_16448;
    [FieldOffset(0x16450)] public uint Unk_16450;
    [FieldOffset(0x174E0)] public ulong Unk_174E0;
    [FieldOffset(0x174E8)] [Source("SpEffect give and character reload traces")] public PlayerIns* MainPlayer;
    [FieldOffset(0x174F0)] public ulong Unk_174F0;
    [FieldOffset(0x17500)] public uint Unk_17500;
    [FieldOffset(0x1750C)] public ushort Unk_1750C;
    [FieldOffset(0x17510)] public WorldChrMan_17510* Unk_17510;
    [FieldOffset(0x17518)] public ulong Unk_17518;
    [FieldOffset(0x17520)] public WorldChrMan_17520* Unk_17520;
    [FieldOffset(0x17528)] public byte Unk_17528;
    [FieldOffset(0x17530)] public WorldChrMan_17530* Unk_17530;
    [FieldOffset(0x17538)] public WorldChrMan_17538* Unk_17538;
    [FieldOffset(0x17540)] public ulong Unk_17540;
    [FieldOffset(0x17548)] public ulong Unk_17548;
    [FieldOffset(0x17550)] public ulong Unk_17550;
    [FieldOffset(0x1755C)] public byte Unk_1755C;
    [FieldOffset(0x17560)] public WorldChrMan_17538* Unk_17560;
    [FieldOffset(0x17570)] public uint Unk_17570;
    [FieldOffset(0x17578)] public ulong Unk_17578;
    [FieldOffset(0x17580)] public WorldChrMan_17538* Unk_17580;
    [FieldOffset(0x17588)] public WorldChrMan_17538* Unk_17588;
    [FieldOffset(0x17590)] public WorldChrMan_17538* Unk_17590;
    [FieldOffset(0x17598)] public WorldChrMan_17598* Unk_17598;
    [FieldOffset(0x175A8)] public WorldChrMan_175A8* Unk_175A8;
    [FieldOffset(0x175B0)] public byte Unk_175B0;
    [FieldOffset(0x175C0)] public ulong Unk_175C0;
    [FieldOffset(0x175C8)] public ulong Unk_175C8;
    [FieldOffset(0x175D0)] public float Unk_175D0;
    [FieldOffset(0x175D4)] public byte Unk_175D4;
    [FieldOffset(0x175D8)] public float Unk_175D8;
    [FieldOffset(0x175DC)] public byte Unk_175DC;
    [FieldOffset(0x17610)] public ulong Unk_17610;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17680)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan;
    [FieldOffset(0x176A0)] public WorldChrMan* Unk_176A0;
    [FieldOffset(0x176B0)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x176D8)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_176D8;
    [FieldOffset(0x176F8)] public WorldChrMan* Unk_176F8;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17708)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17708;
    [FieldOffset(0x17728)] public WorldChrMan* Unk_17728;
    [FieldOffset(0x17738)] public ulong Unk_17738;
    [FieldOffset(0x17740)] public WorldChrMan_17538* Unk_17740;
    [FieldOffset(0x17748)] public WorldChrMan_17538* Unk_17748;
    [FieldOffset(0x17750)] public WorldChrMan_17538* Unk_17750;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17758)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17758;
    [FieldOffset(0x17778)] public WorldChrMan* Unk_17778;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17788)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17788;
    [FieldOffset(0x177A8)] public WorldChrMan* Unk_177A8;
    [FieldOffset(0x177B8)] public ulong Unk_177B8;
    [FieldOffset(0x177C0)] public WorldChrMan_17538* Unk_177C0;
    [FieldOffset(0x177C8)] public WorldChrMan_17538* Unk_177C8;
    [FieldOffset(0x177D0)] public WorldChrMan_17538* Unk_177D0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x177D8)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_177D8;
    [FieldOffset(0x177F8)] public WorldChrMan* Unk_177F8;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17808)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17808;
    [FieldOffset(0x17828)] public WorldChrMan* Unk_17828;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17838)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17838;
    [FieldOffset(0x17858)] public WorldChrMan* Unk_17858;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17868)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17868;
    [FieldOffset(0x17888)] public WorldChrMan* Unk_17888;
    [FieldOffset(0x17898)] public ulong Unk_17898;
    [FieldOffset(0x178A0)] public WorldChrMan_17538* Unk_178A0;
    [FieldOffset(0x178A8)] public WorldChrMan_17538* Unk_178A8;
    [FieldOffset(0x178B0)] public WorldChrMan_17538* Unk_178B0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x178B8)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_178B8;
    [FieldOffset(0x178D8)] public WorldChrMan* Unk_178D8;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x178E8)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_178E8;
    [FieldOffset(0x17908)] public WorldChrMan* Unk_17908;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17918)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17918;
    [FieldOffset(0x17938)] public WorldChrMan* Unk_17938;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17948)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17948;
    [FieldOffset(0x17968)] public WorldChrMan* Unk_17968;
    [FieldOffset(0x17978)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17978;
    [FieldOffset(0x179A0)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_179A0;
    [FieldOffset(0x179C8)] public ulong Unk_179C8;
    [FieldOffset(0x179D0)] public WorldChrMan_17538* Unk_179D0;
    [FieldOffset(0x179D8)] public WorldChrMan_17538* Unk_179D8;
    [FieldOffset(0x179E0)] public WorldChrMan_17538* Unk_179E0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x179E8)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_179E8;
    [FieldOffset(0x17A08)] public WorldChrMan* Unk_17A08;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17A18)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17A18;
    [FieldOffset(0x17A38)] public WorldChrMan* Unk_17A38;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17A48)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17A48;
    [FieldOffset(0x17A68)] public WorldChrMan* Unk_17A68;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17A78)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17A78;
    [FieldOffset(0x17A98)] public WorldChrMan* Unk_17A98;
    [FieldOffset(0x17AA8)] public ulong Unk_17AA8;
    [FieldOffset(0x17AB0)] public WorldChrMan_17538* Unk_17AB0;
    [FieldOffset(0x17AB8)] public WorldChrMan_17538* Unk_17AB8;
    [FieldOffset(0x17AC0)] public WorldChrMan_17538* Unk_17AC0;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17AC8)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17AC8;
    [FieldOffset(0x17AE8)] public WorldChrMan* Unk_17AE8;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17AF8)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17AF8;
    [FieldOffset(0x17B18)] public WorldChrMan* Unk_17B18;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17B28)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17B28;
    [FieldOffset(0x17B48)] public WorldChrMan* Unk_17B48;

    /// <summary>vtable of an embedded CS::CSEzUpdateTask&lt;CS::CSEzRabbitTask,CS::WorldChrManImp&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x17B58)] public nint EzUpdateTask_CSEzRabbitTask_WorldChrMan_17B58;
    [FieldOffset(0x17B78)] public WorldChrMan* Unk_17B78;
    [FieldOffset(0x17B90)] public ulong Unk_17B90;
    [FieldOffset(0x17B98)] public WorldChrMan_17538* Unk_17B98;
    [FieldOffset(0x17BA0)] public WorldChrMan_17538* Unk_17BA0;
    [FieldOffset(0x17BA8)] public WorldChrMan_17538* Unk_17BA8;
    [FieldOffset(0x17BB0)] public ulong Unk_17BB0;
    [FieldOffset(0x17BB8)] public WorldChrMan_17538* Unk_17BB8;
    [FieldOffset(0x17BC0)] public WorldChrMan_17538* Unk_17BC0;
    [FieldOffset(0x17BC8)] public WorldChrMan_17538* Unk_17BC8;
    [FieldOffset(0x17BD0)] public DLNonCopyable DLNonCopyable;
    [FieldOffset(0x17D10)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17D10;
    [FieldOffset(0x17D38)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17D38;
    [FieldOffset(0x17D60)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17D60;
    [FieldOffset(0x17D88)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17D88;
    [FieldOffset(0x17DB0)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17DB0;
    [FieldOffset(0x17DD8)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17DD8;
    [FieldOffset(0x17E00)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17E00;
    [FieldOffset(0x17E28)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_17E28;
}
