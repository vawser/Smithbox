using StudioCore.Memory;

namespace StudioCore.Editors.TextEditor;

/// <summary>
/// The FMG Reloader in DS1 (Prepare to Die, 32-bit; Claude/Tools/X86Exe). MsgMan is DS1R's class with 4-byte pointers: 0x200
/// slots inside the object from +4, by binder entry ID. Its insert allocates from a global allocator (vfn +28), copies the
/// file and turns the string offset table offset at +14 into a pointer; the game frees a block through the heap that owns
/// it, so ours comes from the same allocator.
/// </summary>
public partial class FmgReloader
{
    // insert(id, data, size, name): esi = [MsgMan]; id below the slot count; an empty slot; [allocator]->vfn28(size, 10h)
    private const string MsgMan32InsertAob =
        "51 53 8B 5C 24 14 55 8B 6C 24 10 56 8B 35 ?? ?? ?? ?? 32 C0 57 8B FE 81 FD ?? ?? ?? ?? 73 ?? 83 7C AE 04 00 8D 34 AE 75 ?? 8B 0D ?? ?? ?? ?? 8B 01 8B 50 28 6A 10 53 FF D2";

    // Further in the insert: the +14 fix-up (string offset table → pointer)
    private const string MsgMan32FixupAob = "8B 46 14 83 C4 0C 85 C0 74 05 03 C6 89 46 14";

    // GetLanguage() keeps its result in a global, -1 until it is first asked
    private const string MsgMan32LanguageAob = "A1 ?? ?? ?? ?? 83 F8 FF 75 ?? E8 ?? ?? ?? ?? 83 C0 FE 83 F8";

    // The per-language path getters: call GetLanguage; cmp eax,last; ja; jmp [table+eax*4]; each case starts with
    // mov esi,"msg:/ENGLISH/item.msgbnd"
    private const string MsgMan32PathAob = "56 33 F6 E8 ?? ?? ?? ?? 83 F8 ?? 77 ?? FF 24 85 ?? ?? ?? ??";

    /// <summary>
    /// DS1: finds the MsgMan and allocator globals, the slot count, and the language index with the folder of each
    /// language (FmgReloadAob resolve-32 does the same on the exe)
    /// </summary>
    private bool ResolveMsgMan32(out string error)
    {
        error = "";

        var inserts = Link.ScanWith(MsgMan32InsertAob);
        if (inserts.Count != 1)
        {
            error = LOC.Get("TEXT_FmgReloader_State_Version", $"MsgMan {inserts.Count}");
            return false;
        }

        var (insert, insertBytes) = inserts[0];
        if (GameLink.IndexOf(Link.ReadBytes(insert, 0x80), MsgMan32FixupAob, 0, 0x70) < 0)
        {
            error = LOC.Get("TEXT_FmgReloader_State_Version", "insert layout");
            return false;
        }

        var getters = Link.ScanWith(MsgMan32LanguageAob);
        if (getters.Count != 1)
        {
            error = LOC.Get("TEXT_FmgReloader_State_Version", $"language getter {getters.Count}");
            return false;
        }

        foreach (var (at, bytes) in Link.ScanWith(MsgMan32PathAob))
        {
            if (at + 8 + BitConverter.ToInt32(bytes, 4) != getters[0].At)
                continue;

            var folders = ReadLanguageFolders32(bytes);
            if (folders.All(f => f == ""))
                continue;

            RepoGlobal = Pointer32(insertBytes, 14);
            MsgManSlotCount = BitConverter.ToInt32(insertBytes, 25);
            AllocatorGlobal = Pointer32(insertBytes, 43);
            LanguageIndexAddr = Pointer32(getters[0].Bytes, 1);
            LanguageFolders = folders;
            return true;
        }

        error = LOC.Get("TEXT_FmgReloader_State_Version", "language folders");
        return false;
    }

    /// <summary>The folder of each language index, from a path getter's jump table (see ReadLanguageFolders)</summary>
    private string[] ReadLanguageFolders32(byte[] getter)
    {
        var folders = new string[getter[10] + 1];
        var table = Link.ReadBytes(Pointer32(getter, 16), folders.Length * 4);

        for (var i = 0; i < folders.Length; i++)
        {
            var code = Link.ReadBytes(Pointer32(table, i * 4), 5);
            folders[i] = code[0] == 0xBE ? ItemFolderOf(Link.ReadUnicode(Pointer32(code, 1), 80)) : "";     // mov esi,path
        }

        return folders;
    }

    private static nint Pointer32(byte[] bytes, int at) => (nint)BitConverter.ToUInt32(bytes, at);

    /// <summary>
    /// The 32-bit BuildSwapCode: a stdcall thread body that allocates through vfn +28 (thiscall, size and alignment on the
    /// stack), copies the FMG in, turns +14 into a pointer and swaps the slot in one store. Returns 1, or 0 when the
    /// allocation failed (nothing changed).
    /// </summary>
    private static byte[] BuildSwapCode32(nint allocator, nint staging, int size, nint slot)
    {
        var code = new List<byte>();
        void B(params byte[] b) => code.AddRange(b);
        void Imm(long value) => code.AddRange(BitConverter.GetBytes(checked((uint)value)));

        B(0x56);                             // push esi
        B(0x57);                             // push edi
        B(0xB9); Imm(allocator);             // mov ecx,allocator
        B(0x8B, 0x01);                       // mov eax,[ecx]
        B(0x6A, 0x10);                       // push 10h
        B(0x68); Imm(size);                  // push size
        B(0xFF, 0x50, 0x28);                 // call [eax+28h]
        B(0x85, 0xC0);                       // test eax,eax
        B(0x74, 0x27);                       // je fail
        B(0x8B, 0xF8);                       // mov edi,eax
        B(0xBE); Imm(staging);               // mov esi,staging
        B(0xB9); Imm(size);                  // mov ecx,size
        B(0xF3, 0xA4);                       // rep movsb
        B(0x8B, 0x48, 0x14);                 // mov ecx,[eax+14h]
        B(0x85, 0xC9);                       // test ecx,ecx
        B(0x74, 0x05);                       // je skip
        B(0x03, 0xC8);                       // add ecx,eax
        B(0x89, 0x48, 0x14);                 // mov [eax+14h],ecx
        B(0x87, 0x05); Imm(slot);            // skip: xchg [slot],eax
        B(0xB8, 0x01, 0x00, 0x00, 0x00);     // mov eax,1
        B(0xEB, 0x02);                       // jmp done
        B(0x31, 0xC0);                       // fail: xor eax,eax
        B(0x5F);                             // done: pop edi
        B(0x5E);                             // pop esi
        B(0xC2, 0x04, 0x00);                 // ret 4
        return code.ToArray();
    }
}
