using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrWetModule. How wet the character is</summary>
[GameClass("CS::CSChrWetModule", Vtable = 0x2C15318, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSChrWetModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public uint Unk_10;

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

    [FieldOffset(0x20)]
    public byte Unk_20;

    /// <summary>Height up to which the body is wet.</summary>
    [FieldOffset(0x24)]
    [Source("the update hands it to the model as the height")]
    public float WetHeight;

    [FieldOffset(0x28)]
    public byte Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public float Unk_30;

    [FieldOffset(0x34)]
    public float Unk_34;

    [FieldOffset(0x38)]
    public byte Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public byte Unk_40;

    /// <summary>RemainWetTime in seconds when the current step began.</summary>
    [FieldOffset(0x44)]
    [Source("update 4A3D50 copies RemainWetTime into it when a step ends and divides it by TotalWetTime; 4A4010 starts it at TotalWetTime")]
    public float StepStartWetTime;

    /// <summary>Length of a drying step in seconds. The model's wetness is updated once for each step.</summary>
    [FieldOffset(0x48)]
    [Source("function 4A4010 sets it to TotalWetTime divided by 30, at least 0.1; update 4A3D50 compares StepElapsed with it")]
    public float StepTime;

    /// <summary>Time in seconds since the current step began.</summary>
    [FieldOffset(0x4C)]
    [Source("update 4A3D50 adds the frame time and starts again at StepTime")]
    public float StepElapsed;

    /// <summary>Wetness shown on the model, up to 1.</summary>
    [FieldOffset(0x50)]
    [Source("the update hands it to the model")]
    public float WetRate;

    [FieldOffset(0x5C)]
    public byte Unk_5C;

    [FieldOffset(0x5D)]
    public byte Unk_5D;

    [FieldOffset(0x60)]
    public float Unk_60;

    [FieldOffset(0x64)]
    public byte Unk_64;

    [FieldOffset(0x68)]
    public float Unk_68;
}
