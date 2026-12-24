using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSessionManagerImp</summary>
[GameClass("CS::CSSessionManagerImp", Vtable = 0x2B9F460, Size = 0x358)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x358)]
public unsafe struct CSSessionManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0xC)] public uint Unk_C;
    [FieldOffset(0x10)] public uint Unk_10;
    [FieldOffset(0x1E)] public byte Unk_1E;
    [FieldOffset(0x1F)] public byte Unk_1F;
    [FieldOffset(0x30)] public CSSessionManager_30* Unk_30;
    [FieldOffset(0x38)] public CSMapActivateSynchronizer* MapActivateSynchronizer;
    [FieldOffset(0x40)] public CSVoiceChatManager* VoiceChatManager;
    [FieldOffset(0x58)] public uint Unk_58;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;

    /// <summary>vtable of an embedded DLTX::DLInplaceStr&lt;1,64,DLTX::DLCodedStr&lt;1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA8)] public nint DLInplaceStr_1_64_DLCodedStr_1;
    [FieldOffset(0x168)] public nint Unk_168;
    [FieldOffset(0x170)] public uint Unk_170;
    [FieldOffset(0x174)] public uint Unk_174;
    [FieldOffset(0x180)] public CSPlayerDataMan* PlayerDataMan;
    [FieldOffset(0x188)] public nint Unk_188;
    [FieldOffset(0x198)] public FD4Time FD4Time;
    [FieldOffset(0x1A8)] public FD4Time FD4Time_1A8;
    [FieldOffset(0x1B8)] public CSSessionQos* SessionQos;
    [FieldOffset(0x1C1)] public byte Unk_1C1;
    [FieldOffset(0x1E0)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0x208)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_208;
    [FieldOffset(0x253)] public byte Unk_253;
    [FieldOffset(0x254)] public byte Unk_254;
    [FieldOffset(0x255)] public byte Unk_255;
    [FieldOffset(0x256)] public byte Unk_256;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x2A0)] public nint DLPlainLightMutex;
}
