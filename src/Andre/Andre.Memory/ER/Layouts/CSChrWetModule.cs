using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrWetModule. How wet the character is</summary>
[GameClass("CS::CSChrWetModule", Vtable = 0x2A413C0, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSChrWetModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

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

    /// <summary>Height up to which the body is wet.</summary>
    [FieldOffset(0x24)]
    [Source("the update hands it to the model as the height")]
    public float WetHeight;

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
}
