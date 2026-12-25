using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAiPlatoonScriptCtrl. Runs the Lua functions of a platoon.</summary>
[GameClass("CS::CSAiPlatoonScriptCtrl", Vtable = 0x37B4198, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct CSAiPlatoonScriptCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Script function that starts the platoon.</summary>
    [FieldOffset(0x8)]
    [Source("623320 looks up Platoon%06d_Activate for it")]
    public nint ActivateFunction;

    /// <summary>Not named yet. Seen: returned by 6232A0 virtual CS::CSAiPlatoonScriptCtrl[18].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 6232E0 virtual CS::CSAiPlatoonScriptCtrl[20].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Script function that runs each frame.</summary>
    [FieldOffset(0x78)]
    [Source("623320 looks up Platoon%06d_Update for it")]
    public nint UpdateFunction;

    /// <summary>Script function that ends the platoon.</summary>
    [FieldOffset(0xE8)]
    [Source("623320 looks up Platoon%06d_Deactivate for it")]
    public nint DeactivateFunction;
}
