using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMenuManImp</summary>
[GameClass("CS::CSMenuManImp", Vtable = 0x2AA0FC8, Size = 0x8A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8A0)]
public unsafe struct CSMenuMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSMenuData* MenuData;
    [FieldOffset(0x10)] public PlayerStatusCalculator* PlayerStatusCalculator;
    [FieldOffset(0x1A)] public byte Unk_1A;
    [FieldOffset(0x1C)] public uint Unk_1C;
    [FieldOffset(0x21)] public byte Unk_21;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x80)] public CSPopupMenu* PopupMenu;
    [FieldOffset(0x104)] public uint Unk_104;
    [FieldOffset(0x130)] public uint Unk_130;
    [FieldOffset(0x138)] public uint Unk_138;
    [FieldOffset(0x13C)] public uint Unk_13C;
    [FieldOffset(0x188)] public uint Unk_188;
    [FieldOffset(0x19C)] public uint Unk_19C;
    [FieldOffset(0x1EC)] public uint Unk_1EC;
    [FieldOffset(0x230)] public uint Unk_230;
    [FieldOffset(0x32C)] public uint Unk_32C;
    [FieldOffset(0x330)] public uint Unk_330;
    [FieldOffset(0x338)] public uint Unk_338;
    [FieldOffset(0x340)] public uint Unk_340;
    [FieldOffset(0x390)] public uint Unk_390;
    [FieldOffset(0x394)] public uint Unk_394;
    [FieldOffset(0x398)] public uint Unk_398;
    [FieldOffset(0x47C)] public uint Unk_47C;
    [FieldOffset(0x480)] public uint Unk_480;
    [FieldOffset(0x484)] public uint Unk_484;
    [FieldOffset(0x488)] public uint Unk_488;
    [FieldOffset(0x494)] public uint Unk_494;
    [FieldOffset(0x498)] public uint Unk_498;
    [FieldOffset(0x658)] public byte Unk_658;
    [FieldOffset(0x660)] public CSPlayerMenuCtrl PlayerMenuCtrl;

    /// <summary>vtable of an embedded CS::NullPlayerMenuCtrl, whose own fields aren't traced</summary>
    [FieldOffset(0x6A8)] public nint NullPlayerMenuCtrl;

    /// <summary>vtable of an embedded CS::BackScreenData, whose own fields aren't traced</summary>
    [FieldOffset(0x710)] public nint BackScreenData;

    /// <summary>vtable of an embedded CS::LoadingScreenData, whose own fields aren't traced</summary>
    [FieldOffset(0x720)] public nint LoadingScreenData;
    [FieldOffset(0x798)] public ulong Unk_798;
    [FieldOffset(0x858)] public byte Unk_858;
    [FieldOffset(0x859)] public byte Unk_859;
    [FieldOffset(0x860)] public FeSystemAnnounceViewModel* FeSystemAnnounceViewModel;
    [FieldOffset(0x868)] public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
    [FieldOffset(0x890)] public ulong Unk_890;
    [FieldOffset(0x89A)] public byte Unk_89A;
    [FieldOffset(0x89B)] public byte Unk_89B;
    [FieldOffset(0x89C)] public byte Unk_89C;
    [FieldOffset(0x89D)] public byte Unk_89D;
    [FieldOffset(0x89E)] public byte Unk_89E;
}
