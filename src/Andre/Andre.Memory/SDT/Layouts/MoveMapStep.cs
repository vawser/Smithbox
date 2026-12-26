using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MoveMapStep. Runs the loaded map: loading, playing and leaving it</summary>
[GameClass("NS_SPRJ::MoveMapStep", Vtable = 0x2A3FC88, Size = 0x330)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x330)]
public unsafe struct MoveMapStep
{
    [FieldOffset(0x0)]
    public Step_MoveMapStep Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>The camera of the player.</summary>
    [FieldOffset(0x70)]
    [Source("A6F060 makes it, A6F8A0 destroys it")]
    public ChrCam* ChrCam;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::TestNetStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x90)]
    public nint EzChildStep_TestNetStep;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xC1)]
    public byte Unk_C1;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of NS_SPRJ::SprjFileImp; set to 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Debug menu of the step.</summary>
    [FieldOffset(0x260)]
    [Source("A72B90 makes it, A72B10 removes it")]
    public nint DebugMenu;

    /// <summary>Debug switch that stops the game. A menu entry next to it lets one frame pass.</summary>
    [FieldOffset(0x268)]
    [Source("debug menu A72B90 text Pause; while it is set A6D490 clears the byte that lets the game move on in this frame, except for the single frames the menu asks for (A727C0)")]
    public bool IsPauseSwitchOn;

    [FieldOffset(0x270)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0x298)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_298;

    [FieldOffset(0x2C0)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_2C0;

    [FieldOffset(0x2E8)]
    public SprjEzUpdateTask_SprjEzRabbitNoUpdateTask EzUpdateTask_SprjEzRabbitNoUpdateTask;

    [FieldOffset(0x328)]
    public CSFallDeadStep* FallDeadStep;
}
