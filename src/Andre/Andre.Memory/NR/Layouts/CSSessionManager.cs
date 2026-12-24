using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSessionManagerImp</summary>
[GameClass("CS::CSSessionManagerImp", Vtable = 0x2CA1FD0, Size = 0x860)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x860)]
public unsafe struct CSSessionManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0xC)] public uint Unk_C;
    [FieldOffset(0x10)] public uint Unk_10;
    [FieldOffset(0x19)] public byte Unk_19;
    [FieldOffset(0x1C)] public byte Unk_1C;
    [FieldOffset(0x1E)] public byte Unk_1E;
    [FieldOffset(0x1F)] public byte Unk_1F;
    [FieldOffset(0x20)] public byte Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public CSSessionManager_30* Unk_30;
    [FieldOffset(0x38)] public CSMapActivateSynchronizer* MapActivateSynchronizer;
    [FieldOffset(0x40)] public CSVoiceChatManager* VoiceChatManager;
    [FieldOffset(0x58)] public uint Unk_58;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0xA0)] public ulong Unk_A0;

    /// <summary>vtable of an embedded DLTX::DLInplaceStr&lt;1,64,DLTX::DLCodedStr&lt;1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA8)] public nint DLInplaceStr_1_64_DLCodedStr_1;
    [FieldOffset(0x160)] public byte Unk_160;
    [FieldOffset(0x168)] public CSSessionManager_168* Unk_168;
    [FieldOffset(0x170)] public uint Unk_170;
    [FieldOffset(0x178)] public CSPlayerDataMan* PlayerDataMan;
    [FieldOffset(0x180)] public FD4Time FD4Time;
    [FieldOffset(0x190)] public FD4Time FD4Time_190;
    [FieldOffset(0x1A0)] public CSSessionQos* SessionQos;
    [FieldOffset(0x1A8)] public byte Unk_1A8;
    [FieldOffset(0x1B4)] public uint Unk_1B4;
    [FieldOffset(0x1B8)] public CSInitSyncStep* InitSyncStep;
    [FieldOffset(0x1C0)] public uint Unk_1C0;

    /// <summary>vtable of an embedded CS::CSFixedList&lt;CS::CSSessionManagerImp::MEMBER_LEAVE_INFO_FOR_SERVER_LOG,30&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1C8)] public nint FixedList_MEMBER_LEAVE_INFO_FOR_SERVER_LOG_30;
    [FieldOffset(0x1F0)] public byte Unk_1F0;
    [FieldOffset(0x218)] public byte Unk_218;
    [FieldOffset(0x240)] public byte Unk_240;
    [FieldOffset(0x268)] public byte Unk_268;
    [FieldOffset(0x290)] public byte Unk_290;
    [FieldOffset(0x2B8)] public byte Unk_2B8;
    [FieldOffset(0x684)] public uint Unk_684;
    [FieldOffset(0x688)] public ulong Unk_688;
    [FieldOffset(0x6A0)] public ulong Unk_6A0;
    [FieldOffset(0x6B8)] public ulong Unk_6B8;
    [FieldOffset(0x6C0)] public float Unk_6C0;
    [FieldOffset(0x6C4)] public float Unk_6C4;
    [FieldOffset(0x6C8)] public ulong Unk_6C8;
    [FieldOffset(0x6D0)] public float Unk_6D0;
    [FieldOffset(0x6D8)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0x700)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_700;
    [FieldOffset(0x728)] public ulong Unk_728;
    [FieldOffset(0x730)] public ulong Unk_730;
    [FieldOffset(0x738)] public ulong Unk_738;
    [FieldOffset(0x743)] public byte Unk_743;
    [FieldOffset(0x744)] public ushort Unk_744;
    [FieldOffset(0x750)] public ulong Unk_750;
    [FieldOffset(0x758)] public ulong Unk_758;
    [FieldOffset(0x7C8)] public ulong Unk_7C8;
    [FieldOffset(0x7D4)] public uint Unk_7D4;
    [FieldOffset(0x7D8)] public uint Unk_7D8;
    [FieldOffset(0x7DC)] public ushort Unk_7DC;
    [FieldOffset(0x7E0)] public ulong Unk_7E0;
    [FieldOffset(0x7E8)] public ulong Unk_7E8;
    [FieldOffset(0x820)] public ulong Unk_820;
    [FieldOffset(0x828)] public ulong Unk_828;
}
