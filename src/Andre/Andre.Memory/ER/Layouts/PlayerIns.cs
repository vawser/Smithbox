using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::PlayerIns</summary>
[GameClass("CS::PlayerIns", Vtable = 0x2A81CB0, Size = 0x740)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x740)]
public unsafe struct PlayerIns
{
    [FieldOffset(0x0)] public ChrIns Base;
    [FieldOffset(0x580)] [Source("item and SpEffect traces")] public PlayerGameData* PlayerGameData;
    [FieldOffset(0x588)] public ComManipulator* ComManipulator;
    [FieldOffset(0x590)] public NetAIManipulator* NetAIManipulator;
    [FieldOffset(0x598)] public PlayerSessionHolder PlayerSessionHolder;
    [FieldOffset(0x5B0)] public ulong Unk_5B0;
    [FieldOffset(0x5C8)] public ReplayRecorder* ReplayRecorder;
    [FieldOffset(0x5D0)] public byte Unk_5D0;
    [FieldOffset(0x5D4)] public float Unk_5D4;
    [FieldOffset(0x5D8)] public float Unk_5D8;
    [FieldOffset(0x5E0)] public ulong Unk_5E0;
    [FieldOffset(0x5E8)] public FgModel* FgModel;
    [FieldOffset(0x5F0)] public nint Unk_5F0;
    [FieldOffset(0x5F8)] public uint Unk_5F8;
    [FieldOffset(0x600)] public RngSpEffectEquipCtrl* RngSpEffectEquipCtrl;
    [FieldOffset(0x608)] public WepSpEffectEquipCtrl* WepSpEffectEquipCtrl;
    [FieldOffset(0x610)] public ProSpEffectEquipCtrl* ProSpEffectEquipCtrl;
    [FieldOffset(0x618)] public NpcSpEffectEquipCtrl* NpcSpEffectEquipCtrl;
    [FieldOffset(0x620)] public MapStudioSpEffectEquipCtrl* MapStudioSpEffectEquipCtrl;
    [FieldOffset(0x628)] public uint Unk_628;
    [FieldOffset(0x62C)] public byte Unk_62C;
    [FieldOffset(0x62D)] public byte Unk_62D;
    [FieldOffset(0x630)] public ulong Unk_630;
    [FieldOffset(0x638)] public PlayerIns_638* Unk_638;
    [FieldOffset(0x640)] public ChrAsmModelRes* ChrAsmModelRes;
    [FieldOffset(0x648)] public CSChrAsmModelIns* ChrAsmModelIns;
    [FieldOffset(0x670)] public CSFD4LocationBodyScaleModifier* CSFD4LocationBodyScaleModifier;
    [FieldOffset(0x678)] public float Unk_678;
    [FieldOffset(0x690)] public uint Unk_690;
    [FieldOffset(0x694)] public uint Unk_694;
    [FieldOffset(0x698)] public uint Unk_698;
    [FieldOffset(0x69C)] public byte Unk_69C;
    [FieldOffset(0x6A0)] public ulong Unk_6A0;
    [FieldOffset(0x6A8)] public uint Unk_6A8;
    [FieldOffset(0x6B0)] public ulong Unk_6B0;
    [FieldOffset(0x6B8)] public PlayerIns_6B8* Unk_6B8;
    [FieldOffset(0x6D0)] public uint Unk_6D0;
    [FieldOffset(0x6F0)] public PlayerIns* Unk_6F0;
    [FieldOffset(0x6F8)] public byte Unk_6F8;
    [FieldOffset(0x708)] public FD4Time FD4Time;
    [FieldOffset(0x718)] public byte Unk_718;
}
