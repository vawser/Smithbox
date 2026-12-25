using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MoveMapStep. Runs the loaded map: loading, playing and leaving it</summary>
[GameClass("CS::MoveMapStep", Vtable = 0x2B650B8, Size = 0x4C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4C0)]
public unsafe struct MoveMapStep
{
    [FieldOffset(0x0)]
    public CSStepTask_MoveMapStep Base;

    /// <summary>Not named yet. Seen: passed as rdx to 767340; set to argument r8.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 624460.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>The camera of the player.</summary>
    [FieldOffset(0xF8)]
    [Source("the function that reads the area's LockCamParam ID (B01800) updates the camera through it")]
    public ChrCam* ChrCam;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::TestNetStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x108)]
    public nint EzChildStep_TestNetStep;

    [FieldOffset(0x12A)]
    public byte Unk_12A;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x260)]
    public TWorldShiftMessageListenerProxy_MoveMapStep TWorldShiftMessageListenerProxy_MoveMapStep;

    /// <summary>Not named yet. Seen: set to the result of 1EBD430; passed as rcx to E1D770; tested for 0.</summary>
    [FieldOffset(0x2A8)]
    public ulong Unk_2A8;

    /// <summary>Not named yet. Seen: set to a new object of 28h bytes; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x2B0)]
    public MoveMapStep_2B0* Unk_2B0;

    /// <summary>Not named yet. Seen: set to a new object of 28h bytes; set to 0.</summary>
    [FieldOffset(0x2B8)]
    public nint Unk_2B8;

    [FieldOffset(0x350)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x378)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_378;

    [FieldOffset(0x3A0)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_3A0;

    [FieldOffset(0x3C8)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_3C8;

    [FieldOffset(0x3F0)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_3F0;

    [FieldOffset(0x418)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_418;

    [FieldOffset(0x440)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_440;

    [FieldOffset(0x468)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_468;

    [FieldOffset(0x490)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_490;
}
