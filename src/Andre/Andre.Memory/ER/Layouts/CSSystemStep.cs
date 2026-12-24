using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSystemStep</summary>
[GameClass("CS::CSSystemStep", Vtable = 0x2BD61A0, Size = 0x400)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x400)]
public unsafe struct CSSystemStep
{
    [FieldOffset(0x0)]
    public CSStepTask_CSSystemStep Base;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSDelayDeleteStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xB8)]
    public nint EzChildStep_CSDelayDeleteStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSDbgMenuStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xD8)]
    public nint EzChildStep_CSDbgMenuStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSResStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xF8)]
    public nint EzChildStep_CSResStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSFileStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x118)]
    public nint EzChildStep_CSFileStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSPadStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x138)]
    public nint EzChildStep_CSPadStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSSoundStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x158)]
    public nint EzChildStep_CSSoundStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSGraphicsStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x178)]
    public nint EzChildStep_CSGraphicsStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSScaleformStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x198)]
    public nint EzChildStep_CSScaleformStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSFD4LocationStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1B8)]
    public nint EzChildStep_CSFD4LocationStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSRemoStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1D8)]
    public nint EzChildStep_CSRemoStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSCameraStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1F8)]
    public nint EzChildStep_CSCameraStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::DbgRemoteStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x218)]
    public nint EzChildStep_DbgRemoteStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSDbgDispStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x238)]
    public nint EzChildStep_CSDbgDispStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSReportSystemStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x258)]
    public nint EzChildStep_CSReportSystemStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSDbgIdNameStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x278)]
    public nint EzChildStep_CSDbgIdNameStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSPlaylogSystemStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x298)]
    public nint EzChildStep_CSPlaylogSystemStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSBehStringStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x2B8)]
    public nint EzChildStep_CSBehStringStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSSystemParamStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x2D8)]
    public nint EzChildStep_CSSystemParamStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;CS::CSEventFlagResStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x2F8)]
    public nint EzChildStep_CSEventFlagResStep;

    /// <summary>vtable of an embedded CS::EzChildStep&lt;FD4::FD4StepTemplateInterface&lt;FD4::FD4TaskBase&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x318)]
    public nint EzChildStep_FD4StepTemplateInterface_FD4TaskBase;

    [FieldOffset(0x338)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    [FieldOffset(0x360)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_360;

    [FieldOffset(0x388)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_388;

    [FieldOffset(0x3B0)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_3B0;

    [FieldOffset(0x3D8)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask_3D8;
}
