using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>google_custom_ns::protobuf::MessageLite</summary>
[GameClass("google_custom_ns::protobuf::MessageLite", Vtable = 0x292C758, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct MessageLite
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>vtable of an embedded FSProtobufExtension::ToStringSettings, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint ToStringSettings;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
