using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPlaylogSystemImp</summary>
[GameClass("CS::CSPlaylogSystemImp", Vtable = 0x2BEA380, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct CSPlaylogSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>True when play logs are collected.</summary>
    [FieldOffset(0x10)]
    [Source("checked before every play log is written")]
    public bool IsEnabled;

    /// <summary>Value of the setting that has the logs written locally.</summary>
    [FieldOffset(0x11)]
    [Source("user setting Debug.Report.Funnel.OutputLocal")]
    public bool IsLocalOutputEnabled;

    /// <summary>True turns on the more detailed logs.</summary>
    [FieldOffset(0x12)]
    [Source("user setting Debug.Report.Funnel.SeriousPlaylog")]
    public bool IsSeriousPlaylogEnabled;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x48)]
    public nint FD4TimeTemplate_float;

    /// <summary>Time between two regular logs, in seconds.</summary>
    [FieldOffset(0x50)]
    [Source("the timer after it is set back to this when CSPlaylog_RegularLog is written")]
    public float RegularLogInterval;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x58)]
    public nint FD4TimeTemplate_float_58;

    /// <summary>Time until the next regular log, in seconds.</summary>
    [FieldOffset(0x60)]
    [Source("counted down every frame; writes CSPlaylog_RegularLog at 0")]
    public float RegularLogTimer;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x68)]
    public nint FD4TimeTemplate_float_68;

    [FieldOffset(0x70)]
    public float Unk_70;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint FD4TimeTemplate_float_78;

    [FieldOffset(0x80)]
    public float Unk_80;

    /// <summary>Packed ID of the map the player is in.</summary>
    [FieldOffset(0xC8)]
    [Source("compared with the player's map every frame; a change writes CSPlaylog_ChangeMapInfo")]
    public int CurrentMapId;

    /// <summary>How many times the current map was entered.</summary>
    [FieldOffset(0xCC)]
    [Source("count stored for the map after a change; logged as play_num")]
    public int MapVisitCount;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Number of restarts after a death.</summary>
    [FieldOffset(0xE8)]
    [Source("goes up in CSDeathRestartEvent Start")]
    public int DeathRestartCount;

    [FieldOffset(0xEC)]
    public byte Unk_EC;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x120)]
    public ulong Unk_120;
}
