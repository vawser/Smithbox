using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventCutsceneWarpCtrl</summary>
[GameClass("CS::CSEventCutsceneWarpCtrl", Vtable = 0x2A773A8, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSEventCutsceneWarpCtrl
{
    [FieldOffset(0x0)] public CSStepLocal_CSEventCutsceneWarpCtrl Base;
}
