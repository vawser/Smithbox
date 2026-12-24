using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlaylogSystemImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPlaylogSystemImp", Vtable = 0x2CCC8D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSPlaylogSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>True when play logs are collected.</summary>
    [FieldOffset(0x10)]
    [Source("F7EF40 and 27 more check it before a play log is written")]
    public bool IsEnabled;

    /// <summary>True has the logs written locally.</summary>
    [FieldOffset(0x11)]
    [Source("F7FAD0 checks it")]
    public bool IsLocalOutputEnabled;

    /// <summary>True turns on the more detailed logs.</summary>
    [FieldOffset(0x12)]
    [Source("F7EF40 checks it before CSPlaylog_SeriousPlaylogInfo")]
    public bool IsSeriousPlaylogEnabled;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Time between two regular logs, in seconds.</summary>
    [FieldOffset(0x50)]
    [Source("F7EF40 sets RegularLogTimer back to it after CSPlaylog_RegularLog")]
    public float RegularLogInterval;

    /// <summary>Time until the next regular log, in seconds.</summary>
    [FieldOffset(0x60)]
    [Source("F7EF40 counts it down and writes CSPlaylog_RegularLog")]
    public float RegularLogTimer;

    [FieldOffset(0x68)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x78)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_78;

    [FieldOffset(0xC8)]
    public byte Unk_C8;

    /// <summary>Packed ID of the map the player is in.</summary>
    [FieldOffset(0xCC)]
    [Source("F7EF40 compares it with the player's map; a change writes CSPlaylog_ChangeMapInfo")]
    public int CurrentMapId;

    /// <summary>How many times the current map was entered.</summary>
    [FieldOffset(0xD0)]
    [Source("F7EF40 stores it; F7FAD0 logs it as play_num")]
    public int MapVisitCount;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Number of restarts after a death.</summary>
    [FieldOffset(0xF0)]
    [Source("F7EEB0 counts it up, F7EE50 reads it")]
    public int DeathRestartCount;

    [FieldOffset(0xF4)]
    public byte Unk_F4;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;
}
