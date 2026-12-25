using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MoveMapStep. Runs the loaded map: loading, playing and leaving it</summary>
[GameClass("CS::MoveMapStep", Vtable = 0x3A5CFA0, Size = 0x2110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2110)]
public unsafe struct MoveMapStep
{
    [FieldOffset(0x0)]
    public CSStepTask_MoveMapStep Base;

    /// <summary>Camera set the map is drawn with.</summary>
    [FieldOffset(0x100)]
    [Source("constructor 1269760 stores its argument, which InGameStep makes with B99230; the field area and the HUD manager get it from here")]
    public GameRend* GameRend;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>The camera of the player.</summary>
    [FieldOffset(0x110)]
    [Source("constructor 1269760 makes it and gives it to the character manager and the lock-on manager")]
    public ChrCam* ChrCam;

    /// <summary>Not named yet. Seen: copied to WorldChrMan&lt;CS::WorldChrManImp&gt;+A798 (CS::MoveMapStep+118*); set to a new object of 1B0h bytes; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x118)]
    public MoveMapStep_118* Unk_118;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::TestNetStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x130)]
    public nint EzChildStep_TestNetStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;FD4::FD4StepTemplateInterface&lt;FD4::FD4TaskBase&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x148)]
    public nint EzChildStep_FD4StepTemplateInterface_FD4TaskBase;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x168)]
    public byte Unk_168;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x170)]
    public ulong Unk_170;

    [FieldOffset(0x2A0)]
    public TWorldShiftMessageListenerProxy_MoveMapStep TWorldShiftMessageListenerProxy_MoveMapStep;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; add 8.</summary>
    [FieldOffset(0x2C8)]
    public ulong Unk_2C8;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x1C08)]
    public ulong Unk_1C08;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to virtual 30 of CS::CSFileImp; set to 0.</summary>
    [FieldOffset(0x1C10)]
    public ulong Unk_1C10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 12796E0.</summary>
    [FieldOffset(0x1C18)]
    public ulong Unk_1C18;

    /// <summary>Not named yet. Seen: set to the result of 1271980; points to an object: reads its +0 (UInt64); passed as r9 to 1279600.</summary>
    [FieldOffset(0x1C20)]
    public ulong Unk_1C20;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1C28)]
    public ulong Unk_1C28;

    [FieldOffset(0x1C48)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x1C70)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1C70;

    [FieldOffset(0x1C98)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1C98;

    [FieldOffset(0x1CC0)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1CC0;

    [FieldOffset(0x1CE8)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1CE8;

    [FieldOffset(0x1D10)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1D10;

    [FieldOffset(0x1D38)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1D38;

    [FieldOffset(0x1D60)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1D60;

    [FieldOffset(0x1D88)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1D88;

    [FieldOffset(0x1DB0)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1DB0;

    [FieldOffset(0x1DD8)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1DD8;

    [FieldOffset(0x1E00)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_1E00;

    [FieldOffset(0x1E28)]
    public CSEzTask EzTask;

    /// <summary>Not named yet. Seen: set to the result of 17C48E0; points to an object: reads its +0 (UInt64); passed as rcx to virtual 8 of CS::MoveMapStep+20F8.</summary>
    [FieldOffset(0x20F8)]
    public MoveMapStep_20F8* Unk_20F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; tested for 0.</summary>
    [FieldOffset(0x2100)]
    public ulong Unk_2100;
}
