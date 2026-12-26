using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSStayParamRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSStayParamRepositoryImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSStayParamRepository
{
    /// <summary>Not named yet. Seen: compared with argument rdx.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;
}
