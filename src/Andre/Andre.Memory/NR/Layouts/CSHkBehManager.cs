using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkBehManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6E)]
public unsafe struct CSHkBehManager
{
    /// <summary>Havok behavior world that runs all behavior graphs</summary>
    [FieldOffset(0x8)]
    [Source("D58960 steps it each frame")]
    public CSHkBehWorld* BehaviorWorld;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Builds the behavior characters while their files load</summary>
    [FieldOffset(0x38)]
    [Source("D57A85 releases it when the behavior manager ends; same place as in ER")]
    public nint CharacterCreator;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x68)]
    public int Unk_68;

    /// <summary>Whether behaviors are run on several threads</summary>
    [FieldOffset(0x6C)]
    [Source("D58960 then runs \"TthkbWorld::customStepMultithreaded\", else \"stepSingleThreaded\"")]
    public bool IsMultithreaded;

    [FieldOffset(0x6D)]
    public byte Unk_6D;
}
