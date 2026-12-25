using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrWeaponModule. The weapons in all slots: ammunition, reloading, heat and firing</summary>
[GameClass("CS::CSChrWeaponModule", Vtable = 0x3829510, Size = 0x90F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90F8)]
public unsafe struct CSChrWeaponModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Character of slot 0, the first of 32 weapon slots of 480 bytes.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 8FF880; 905850 returns 10 + slot * 480")]
    public nint Slot0Owner;

    /// <summary>Not named yet. Seen: returned by 9031A0 virtual CS::CSChrWeaponModule[18]; passed as rcx to 90E5A0; passed as rcx to 90E3C0.</summary>
    [FieldOffset(0x38)]
    public byte Unk_38;

    /// <summary>Not named yet. Seen: returned by 903B80 virtual CS::CSChrWeaponModule[20].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: address passed as r9 to 24F4E0.</summary>
    [FieldOffset(0x460)]
    public ulong Unk_460;

    /// <summary>Not named yet. Seen: is an index into a table at CS::CSChrWeaponModule+460.</summary>
    [FieldOffset(0x470)]
    public ulong Unk_470;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x478)]
    public ulong Unk_478;

    /// <summary>Not named yet. Seen: returned by 901980; passed as rdx to 90C9E0; set to 0.</summary>
    [FieldOffset(0x9010)]
    public byte Unk_9010;

    /// <summary>Weight the arms can carry (Arms Load Limit).</summary>
    [FieldOffset(0x90E4)]
    [Source("90CA90 adds up EquipParamProtector.armMaxWeight of the equipped frame parts")]
    public float ArmMaxWeight;

    /// <summary>Weight of the hand weapons as a share of ArmMaxWeight: above 1 the arms are overloaded.</summary>
    [FieldOffset(0x90E8)]
    [Source("90CA90 divides the weight of the weapons in both hands by ArmMaxWeight; 9092C0 looks the weapons' penalty up with it as a percentage")]
    public float ArmLoadRate;
}
