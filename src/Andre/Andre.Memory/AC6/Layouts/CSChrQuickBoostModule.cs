using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrQuickBoostModule. Quick Boost: its reload time and speed</summary>
[GameClass("CS::CSChrQuickBoostModule", Vtable = 0x3823CF0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrQuickBoostModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>A Quick Boost is under way in this frame.</summary>
    [FieldOffset(0x10)]
    [Source("update 8E31C0 sets it when 11 was set in the frame before and else clears it")]
    public bool IsQuickBoosting;

    /// <summary>A Quick Boost was asked for in this frame.</summary>
    [FieldOffset(0x11)]
    [Source("update 8E31C0 turns it into IsQuickBoosting and clears it")]
    public bool IsQuickBoostRequested;

    /// <summary>Movement speed of the frame, from which the Quick Boost starts.</summary>
    [FieldOffset(0x20)]
    [Source("update 8E31C0 copies it from the movement module (845B10); 8E2ED0 takes the direction from it")]
    public Vector4 Velocity;

    /// <summary>Seconds left before the next Quick Boost.</summary>
    [FieldOffset(0x30)]
    [Source("8E30D0 sets it to EquipParamBooster.QB_ReloadTimeSec times the rate for the weight (BA41A0, QB_RegWeight); 8E31C0 counts it down")]
    public float ReloadTimer;

    /// <summary>Not named yet. Seen: returned by 8E2EB0 virtual CS::CSChrQuickBoostModule[18].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;
}
