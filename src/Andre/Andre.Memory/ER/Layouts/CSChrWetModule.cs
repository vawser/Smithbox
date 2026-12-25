using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrWetModule. How wet the character is</summary>
[GameClass("CS::CSChrWetModule", Vtable = 0x2A413C0, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSChrWetModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Which of the model's two water lines the next WetHeight goes to, 0 or 1.</summary>
    [FieldOffset(0x10)]
    [Source("update 489E80 hands WetHeight to one of two model functions by it and then goes to the other")]
    public int HeightSlot;

    /// <summary>WetAspectParam row of what the character is wet with.</summary>
    [FieldOffset(0x14)]
    [Source("the update looks WetAspectParam up with it")]
    public int WetAspectParamId;

    /// <summary>Full drying time in seconds.</summary>
    [FieldOffset(0x18)]
    [Source("set with RemainWetTime, which is divided by it")]
    public float TotalWetTime;

    /// <summary>Time in seconds left until the character is dry.</summary>
    [FieldOffset(0x1C)]
    [Source("the update counts it down")]
    public float RemainWetTime;

    /// <summary>The character is wet only up to WetHeight, not all over.</summary>
    [FieldOffset(0x20)]
    [Source("function 48A3F0 stores its argument here and takes the character's full height instead of a water height when it is off")]
    public bool IsWetToHeight;

    /// <summary>Height up to which the body is wet.</summary>
    [FieldOffset(0x24)]
    [Source("the update hands it to the model as the height")]
    public float WetHeight;

    /// <summary>Bit 0: IsHeightPending. WetHeight still has to be given to the model (function 48A3F0 sets it when the feet are below the height; update 489E80 clears it after giving WetHeight to the model)</summary>
    [FieldOffset(0x28)]
    public byte Flags_28;
    public readonly bool IsHeightPending => (Flags_28 >> 0 & 1) != 0;

    /// <summary>WetAspectParam row of a wetness that begins at the next update; -1 if there is none.</summary>
    [FieldOffset(0x2C)]
    [Source("functions 48A3F0 and 489CB0 set it; 48A170 takes it over and sets it to -1")]
    public int NextWetAspectParamId;

    /// <summary>Full drying time in seconds of the next wetness.</summary>
    [FieldOffset(0x30)]
    [Source("function 48A170 copies it to TotalWetTime")]
    public float NextTotalWetTime;

    /// <summary>Time left in seconds of the next wetness.</summary>
    [FieldOffset(0x34)]
    [Source("function 48A170 uses it for RemainWetTime and clears it")]
    public float NextRemainWetTime;

    /// <summary>IsWetToHeight of the next wetness.</summary>
    [FieldOffset(0x38)]
    [Source("function 48A170 copies it to IsWetToHeight")]
    public bool IsNextWetToHeight;

    /// <summary>WetHeight of the next wetness.</summary>
    [FieldOffset(0x3C)]
    [Source("function 48A170 copies it to WetHeight")]
    public float NextWetHeight;

    /// <summary>Bit 0: IsNextHeightPending. IsHeightPending of the next wetness (function 48A170 copies it to IsHeightPending)</summary>
    [FieldOffset(0x40)]
    public byte Flags_40;
    public readonly bool IsNextHeightPending => (Flags_40 >> 0 & 1) != 0;

    /// <summary>RemainWetTime in seconds when the current step began.</summary>
    [FieldOffset(0x44)]
    [Source("update 489E80 copies RemainWetTime into it when a step ends and divides it by TotalWetTime; 48A170 starts it at TotalWetTime")]
    public float StepStartWetTime;

    /// <summary>Length of a drying step in seconds. The model's wetness is updated once for each step.</summary>
    [FieldOffset(0x48)]
    [Source("function 48A170 sets it to TotalWetTime divided by 30, at least 0.1; update 489E80 compares StepElapsed with it")]
    public float StepTime;

    /// <summary>Time in seconds since the current step began.</summary>
    [FieldOffset(0x4C)]
    [Source("update 489E80 adds the frame time and starts again at StepTime")]
    public float StepElapsed;

    /// <summary>Wetness shown on the model, up to 1.</summary>
    [FieldOffset(0x50)]
    [Source("the update hands it to the model")]
    public float WetRate;

    /// <summary>Not named yet. Seen: passed as xmm1 to 9ED0E0; passed as xmm1 to 9F3160; set to 1f.</summary>
    [FieldOffset(0x54)]
    public float Unk_54;

    /// <summary>Not named yet. Seen: passed as xmm1 to 9ED020; passed as xmm1 to 9F2DA0; set to 1f.</summary>
    [FieldOffset(0x58)]
    public float Unk_58;

    /// <summary>A wetness with another WetAspectParam row began, so the model is updated without waiting for the next step.</summary>
    [FieldOffset(0x5C)]
    [Source("function 48A170 sets it when the row changes, not for a new drying time alone; update 489E80 then updates the model at once and clears it")]
    public bool IsWetnessChanged;

    /// <summary>Debug: the character is kept wet with the test values.</summary>
    [FieldOffset(0x5D)]
    [Source("function 48A170 wets the character from the three values below while it is set")]
    public bool IsTestWetForced;

    /// <summary>Debug: water height of the forced wetness.</summary>
    [FieldOffset(0x60)]
    [Source("function 48A170 uses it as height while IsTestWetForced is set")]
    public float TestWetHeight;

    /// <summary>Debug: WetAspectParam row of the forced wetness.</summary>
    [FieldOffset(0x64)]
    [Source("function 48A170 uses it as row while IsTestWetForced is set and it isn't 0")]
    public byte TestWetAspectParamId;

    /// <summary>Debug: drying time in seconds of the forced wetness.</summary>
    [FieldOffset(0x68)]
    [Source("function 48A170 uses it as total and remaining time while IsTestWetForced is set")]
    public float TestWetTime;
}
