using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjSystemStep</summary>
[GameClass("NS_SPRJ::SprjSystemStep", Vtable = 0x2BCA8F8, Size = 0x390)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x390)]
public unsafe struct SprjSystemStep
{
    [FieldOffset(0x0)]
    public SprjStepTask_SprjSystemStep Base;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::DelayDeleteStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xB8)]
    public nint EzChildStep_DelayDeleteStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::DbgMenuStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xD8)]
    public nint EzChildStep_DbgMenuStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjResStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xF8)]
    public nint EzChildStep_SprjResStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjFileStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x118)]
    public nint EzChildStep_SprjFileStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::PadStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x138)]
    public nint EzChildStep_PadStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjSoundStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x158)]
    public nint EzChildStep_SprjSoundStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjGraphicsStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x178)]
    public nint EzChildStep_SprjGraphicsStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjScaleformStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x198)]
    public nint EzChildStep_SprjScaleformStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjFD4LocationStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1B8)]
    public nint EzChildStep_SprjFD4LocationStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjRemoStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1D8)]
    public nint EzChildStep_SprjRemoStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjCameraStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1F8)]
    public nint EzChildStep_SprjCameraStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::DbgRemoteStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x218)]
    public nint EzChildStep_DbgRemoteStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjDbgDispStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x238)]
    public nint EzChildStep_SprjDbgDispStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjReportSystemStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x258)]
    public nint EzChildStep_SprjReportSystemStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjDbgIdNameStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x278)]
    public nint EzChildStep_SprjDbgIdNameStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjPlaylogSystemStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x298)]
    public nint EzChildStep_SprjPlaylogSystemStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjHkBehaviorStringIdStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x2B8)]
    public nint EzChildStep_SprjHkBehaviorStringIdStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::CSProfileAllocatorStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x2D8)]
    public nint EzChildStep_CSProfileAllocatorStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;FD4::FD4StepTemplateInterface&lt;FD4::FD4TaskBase&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x2F8)]
    public nint EzChildStep_FD4StepTemplateInterface_FD4TaskBase;

    [FieldOffset(0x318)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0x340)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_340;

    [FieldOffset(0x368)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask_368;
}
