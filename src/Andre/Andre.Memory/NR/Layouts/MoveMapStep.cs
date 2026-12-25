using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MoveMapStep. Runs the loaded map: loading, playing and leaving it</summary>
[GameClass("CS::MoveMapStep", Vtable = 0x2C88718, Size = 0x440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x440)]
public unsafe struct MoveMapStep
{
    [FieldOffset(0x0)]
    public CSStepTask_MoveMapStep Base;

    /// <summary>Not named yet. Seen: passed as rdx to 7B5210; set to argument r8.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 636810.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>The camera of the player.</summary>
    [FieldOffset(0x100)]
    [Source("constructor C2FC30 takes it from CSCameraImp (379200); C33E70 updates the camera (36D740) through it")]
    public ChrCam* ChrCam;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::TestNetStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x110)]
    public nint EzChildStep_TestNetStep;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x132)]
    public byte Unk_132;

    /// <summary>Not named yet. Seen: passed as rdx to virtual 30 of CS::CSFileImp; tested for 0; set to 0.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x250)]
    public TWorldShiftMessageListenerProxy_MoveMapStep TWorldShiftMessageListenerProxy_MoveMapStep;

    /// <summary>Not named yet. Seen: set to a new object of C8h bytes; points to an object: reads its +0 (UInt64); passed as rcx to C3E4D0.</summary>
    [FieldOffset(0x270)]
    public MoveMapStep_270* Unk_270;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::MoveMapStep+280; tested for 0.</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;

    [FieldOffset(0x2C8)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x2F0)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_2F0;

    [FieldOffset(0x318)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_318;

    [FieldOffset(0x340)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_340;

    [FieldOffset(0x368)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_368;

    [FieldOffset(0x390)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_390;

    [FieldOffset(0x3B8)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_3B8;

    [FieldOffset(0x3E0)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_3E0;

    [FieldOffset(0x408)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_408;
}
