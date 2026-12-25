using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrGrassHitModule. Finds the grass the character walks through</summary>
[GameClass("CS::CSChrGrassHitModule", Vtable = 0x2A3CA48, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrGrassHitModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Kind of grass the character is in; 0 is none.</summary>
    [FieldOffset(0x10)]
    [Source("update 44F850 casts for grass; 44FA20 hands a change to the sound")]
    public byte GrassHitType;

    /// <summary>GrassHitType of the frame before.</summary>
    [FieldOffset(0x11)]
    [Source("update 44F850 copies GrassHitType into it")]
    public byte PreviousGrassHitType;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint FD4TimeTemplate_float;

    /// <summary>Time in seconds until the next check.</summary>
    [FieldOffset(0x20)]
    [Source("update 44F850 counts it down and casts at 0")]
    public float CheckTimer;

    /// <summary>Time in seconds between checks.</summary>
    [FieldOffset(0x28)]
    [Source("update 44F850 adds it to CheckTimer")]
    public float CheckInterval;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Fixed GrassHitType for tests; -1 is none.</summary>
    [FieldOffset(0x38)]
    [Source("update 44F850 uses it instead of the cast unless it is negative")]
    public int GrassHitTypeOverride;
}
