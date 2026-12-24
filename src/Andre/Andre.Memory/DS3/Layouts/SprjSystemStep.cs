using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjSystemStep</summary>
[GameClass("NS_SPRJ::SprjSystemStep", Vtable = 0x29B08A8, Size = 0x2A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A0)]
public unsafe struct SprjSystemStep
{
    [FieldOffset(0x0)]
    public SprjStepTask_SprjSystemStep Base;

    [FieldOffset(0xC0)]
    public uint Unk_C0;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::DelayDeleteStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xC8)]
    public nint EzChildStep_DelayDeleteStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::DbgMenuStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xE0)]
    public nint EzChildStep_DbgMenuStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjResStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xF8)]
    public nint EzChildStep_SprjResStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjFileStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x110)]
    public nint EzChildStep_SprjFileStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::PadStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x128)]
    public nint EzChildStep_PadStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjSoundStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x140)]
    public nint EzChildStep_SprjSoundStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjGraphicsStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x158)]
    public nint EzChildStep_SprjGraphicsStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjScaleformStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x170)]
    public nint EzChildStep_SprjScaleformStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjFD4LocationStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x188)]
    public nint EzChildStep_SprjFD4LocationStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjRemoStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1A0)]
    public nint EzChildStep_SprjRemoStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjCameraStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1B8)]
    public nint EzChildStep_SprjCameraStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::DbgRemoteStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1D0)]
    public nint EzChildStep_DbgRemoteStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjDbgDispStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1E8)]
    public nint EzChildStep_SprjDbgDispStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjReportSystemStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x200)]
    public nint EzChildStep_SprjReportSystemStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjDbgIdNameStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x218)]
    public nint EzChildStep_SprjDbgIdNameStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjPlaylogSystemStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x230)]
    public nint EzChildStep_SprjPlaylogSystemStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::SprjHkBehaviorStringIdStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x248)]
    public nint EzChildStep_SprjHkBehaviorStringIdStep;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;FD4::FD4StepTemplateInterface&lt;FD4::FD4TaskBase&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x260)]
    public nint EzChildStep_FD4StepTemplateInterface_FD4TaskBase;

    [FieldOffset(0x278)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;
}
