using StudioCore.Application;
using StudioCore.Memory;
using System.Text;

namespace StudioCore.Editors.TextEditor;

/// <summary>
/// The FMG Reloader's work in a running game (ER, NR, AC6, DS3, SDT, DS1, DS1R, DS2, DS2S), over the project's shared GameLink: reads which FMGs
/// the game holds, and replaces one with the editor's copy. See Claude/Documentation/Text Editor.md (FMG Reloader) and
/// Text Editor.md (FMG Reloader). The connection itself (which exe, the process handle) is GameLink's.
///
/// How the games hold text (found at runtime by code shapes, checked on every exe by Claude/Tools/FmgReloadAob).
/// ER, NR, AC6, DS3 and SDT share the FD4 message repository:
///   MsgRepositoryImp (singleton) +08 version array (one version), +10 version count, +14 slot count
///     (ER/DS3/SDT 0x200, NR 0x206, AC6 0xD3), allocator at +30 (DS3 +38; read from the insert's code), vfn +50 = alloc
///   [[repo+8]][id] = the FMG of binder entry id: the file's bytes, copied into the game heap, with the string offset
///     table offset at +18 turned into a pointer. Lookups binary-search it in place and return pointers into it.
///
/// DS1R (FmgReloadAob resolve-ds1r) has the older MsgMan instead: 0x200 slots inside the object from +8, also indexed by
/// binder entry id, allocated from a global allocator (vfn +50). Its version 1 FMGs keep their 32-bit offsets relative to
/// the block, so a block is an unchanged copy of the file. DS1: FmgReloader.Ds1.cs. DS2 and DS2S: FmgReloader.Ds2.cs.
///
/// A reload allocates a new block from the game's allocator, copies the FMG in, fixes +18 (FD4; DS1 +14) and swaps the slot pointer in
/// one store, on a thread in the game. The old block is kept (not freed): text the game already fetched may still point
/// into it. DS2 and DS2S need no thread, see there.
/// </summary>
public partial class FmgReloader
{
    public enum ReloadOutcome { Reloaded, NotFound, Failed }

    public record ReloadResult(string Label, ReloadOutcome Outcome, string Message, DateTime At);

    /// <summary>An FMG the game holds: its binder entry ID, string count and whether this session replaced it</summary>
    public record GameFmg(int Id, int StringCount, bool Replaced);

    /// <summary>
    /// An FMG to send: binder entry ID (DS2: TextIdOf), a label for the history, its bytes, where it came from, and its entry ID range
    /// for the identity check (Min > Max when it has no entries: not checked)
    /// </summary>
    public record SendItem(int Id, string Label, byte[] Bytes, string ContainerPath, int MinId, int MaxId);

    /// <summary>Where a send came from, shown in the history</summary>
    public enum SendSource { Selected, Container, Modified, Save, History }

    // Updated by the background tasks, read by the UI
    public volatile string Language = "";
    public volatile IReadOnlyList<GameFmg> Fmgs = Array.Empty<GameFmg>();
    public volatile bool IsPolling;
    public volatile bool IsReloading;
    public volatile ReloadResult LastReload;
    public DateTime? LastPoll { get; private set; }

    /// <summary>Bytes of replaced FMG blocks left in the game this session</summary>
    public long KeptBytes => Interlocked.Read(ref keptBytes);
    private long keptBytes;

    /// <summary>How a game holds its text: the FD4 message repository, DS1's MsgMan, or DS2's loose files</summary>
    public enum MessageLayout { Fd4, MsgMan, LooseText }

    /// <summary>
    /// What differs per game: the binders the reloader may send. Each group lists the candidates for one binder, most
    /// complete first. The one the game loaded is told apart by which slots are filled (DS3 loads item/menu_dlc2 or
    /// _dlc1 depending on DLC ownership). ngword and sellregion are left out everywhere: ngword's only FMG has binder
    /// ID 1, the same as menu's first FMG, and it doesn't go through the message repository.
    /// DS2 has no binders, so no groups.
    /// The executable to attach to is GameLink's (Assets/Game Link).
    /// </summary>
    public record GameProfile(ProjectType Type, string[][] Groups, MessageLayout Layout = MessageLayout.Fd4, int PointerSize = 8)
    {
        /// <summary>The version byte of this game's FMGs: 2 has 64-bit string offsets, 1 has 32-bit ones</summary>
        public int FmgVersion => Layout is MessageLayout.Fd4 ? 2 : 1;

        // The FMG header's size (the groups follow it) and the size of a group
        public int FmgHeaderSize => Layout is MessageLayout.Fd4 ? 0x28 : 0x1C;
        public int FmgGroupSize => Layout is MessageLayout.Fd4 ? 0x10 : 0xC;

        public bool IsCandidate(string containerName) =>
            Groups.Any(g => g.Contains(containerName, StringComparer.OrdinalIgnoreCase));
    }

    public static readonly GameProfile[] Profiles =
    {
        new(ProjectType.ER, new[] { new[] { "item_dlc02" }, new[] { "menu_dlc02" } }),
        new(ProjectType.NR, new[] { new[] { "item_dlc01" }, new[] { "menu_dlc01" } }),
        new(ProjectType.AC6, new[] { new[] { "item" }, new[] { "menu" } }),
        new(ProjectType.DS3, new[] { new[] { "item_dlc2", "item_dlc1" }, new[] { "menu_dlc2", "menu_dlc1" } }),
        new(ProjectType.SDT, new[] { new[] { "item" }, new[] { "menu" } }),
        new(ProjectType.DS1, new[] { new[] { "item" }, new[] { "menu" } }, MessageLayout.MsgMan, 4),
        new(ProjectType.DS1R, new[] { new[] { "item" }, new[] { "menu" } }, MessageLayout.MsgMan),
        new(ProjectType.DS2, Array.Empty<string[]>(), MessageLayout.LooseText, 4),
        new(ProjectType.DS2S, Array.Empty<string[]>(), MessageLayout.LooseText),
    };

    public static GameProfile ProfileFor(ProjectType type) => Profiles.FirstOrDefault(p => p.Type == type);

    /// <summary>The game's binders, or null when the FMG Reloader doesn't support this game</summary>
    public readonly GameProfile Profile;

    private readonly ProjectEntry Project;

    public FmgReloader(ProjectEntry project)
    {
        Project = project;
        Profile = ProfileFor(project.Descriptor.ProjectType);
    }

    /// <summary>The project's connection to the game, shared with the other live tools</summary>
    public GameLink Link => Project.Handler.GameLink;

    /// <summary>Whether this game has binders here and a game link</summary>
    public bool IsSupported => Profile != null && Link.IsSupported;

    // Found for one attach of the link
    private int ResolvedFor = -1;
    private nint RepoGlobal, LanguageIndexAddr, LanguageTableAddr;
    private int LanguageCount;      // 0 when the getter has no bounds check (AC6): read until an entry isn't a language code
    private int AllocatorOffset;    // +30, or +38 in DS3: read from the insert's code

    // DS1 and DS1R; the folders also DS2
    private nint AllocatorGlobal;
    private int MsgManSlotCount;
    private string[] LanguageFolders = Array.Empty<string>();   // by language index, "" where the game has no folder

    // Why the text can't be read while the link is attached (not found in this version, not loaded yet), or null
    private volatile string Problem;
    private volatile bool ProblemIsFailure;

    /// <summary>
    /// The state to show: the link's, or the reloader's own when the link is attached but the text can't be read
    /// </summary>
    public GameLink.LinkState State =>
        Link.State is GameLink.LinkState.Attached && Problem != null && ProblemIsFailure ? GameLink.LinkState.Failed : Link.State;

    public string StateMessage =>
        Link.State is GameLink.LinkState.Attached && Problem != null ? Problem : Link.StateMessage;

    /// <summary>Whether the link is attached and the message repository was found</summary>
    public bool IsReady => Link.State is GameLink.LinkState.Attached && ResolvedFor == Link.AttachId && RepoGlobal != 0;

    // Slot pointers this session wrote, so the list can mark them
    private readonly Dictionary<int, nint> Replaced = new();

    // The FD4 singleton check: mov reg,[global]; test reg,reg; jne; lea r9,["MsgRepository"]
    private const string SingletonCheckAob = "48 8B ?? ?? ?? ?? ?? 48 85 ?? 75 ?? 4C 8D 0D ?? ?? ?? ??";
    private static readonly byte[] RepositoryName = Encoding.ASCII.GetBytes("MsgRepository\0");

    // Insert wrappers (repo, id, data, size, name) → FD4 insert(repo, version 0, id, data, size, name): int id
    // (ER, NR, DS3, SDT) or short id (AC6). Each ends with the call.
    private static readonly string[] InsertWrapperAobs =
    {
        "48 83 EC 38 48 8B 44 24 60 48 89 44 24 28 4C 89 4C 24 20 4D 8B C8 44 8B C2 33 D2 E8",
        "48 83 EC 38 48 8B 44 24 60 4D 8B D0 48 89 44 24 28 4C 89 4C 24 20 4D 8B CA 44 0F BF C2 33 D2 E8",
    };

    // In the FD4 insert: the +18 fix-up (string offset table → pointer)
    private static readonly string[] InsertFixupAobs =
    {
        "48 8B ?? 18 48 85 C0 74 ?? 48 03 ?? 48 89 ?? 18",
        "48 85 C0 74 ?? 49 03 C6 49 89 46 18",      // SDT: other loads between the first two instructions
    };

    private const int VersionArrayOffset = 0x8, VersionCountOffset = 0x10, SlotCountOffset = 0x14;

    // mov ecx,[langIndex]; call GetLanguageFolder; mov r8,rax; lea rdx,[msg:/%s/... path]. sellregion's uses a region
    // index instead, so it is skipped.
    private const string LanguageSiteAob = "8B 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 4C 8B C0 48 8D 15 ?? ?? ?? ??";

    // DS1R: the MsgMan insert wrapper (id, data, size, name), which ends by calling insert(MsgMan, id, data, size, name)
    private const string MsgManWrapperAob = "48 83 EC 38 4C 89 4C 24 20 4D 8B C8 4C 8B C2 8B D1 48 8B 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 83 C4 38 C3";

    // In that insert: cmp edx,slot count; an empty slot at [MsgMan+id*8+8]; mov rcx,[allocator]. Then call [rax+50h].
    private const string MsgManInsertAob = "81 FA ?? ?? ?? ?? 0F 83 ?? ?? ?? ?? 48 89 74 24 48 8B C7 48 8D 34 FD 00 00 00 00 48 83 7C 0E 08 00 75 ?? 48 8B 0D ?? ?? ?? ??";

    // DS1R: GetLanguage() keeps its result in a global, -1 until it is first asked
    private const string MsgManLanguageAob = "48 83 EC 28 8B 05 ?? ?? ?? ?? 83 F8 FF 0F 85 ?? ?? ?? ?? E8";

    // DS1R: the per-language path getters: call GetLanguage; cmp eax,last; ja; a jump table of rvas; each case starts
    // with lea rbx,["msg:/ENGLISH/item.msgbnd"]
    private const string MsgManPathAob = "E8 ?? ?? ?? ?? 83 F8 ?? 0F 87 ?? ?? ?? ?? 48 8D 15 ?? ?? ?? ?? 48 98 8B 8C 82 ?? ?? ?? ?? 48 03 CA FF E1";

    /// <summary>
    /// Starts a background read of the game's language and FMG table, unless one is running
    /// </summary>
    public void RequestPoll()
    {
        if (IsPolling)
            return;

        IsPolling = true;

        Task.Run(() =>
        {
            try
            {
                lock (Link.Lock)
                {
                    if (EnsureReady())
                        Poll();
                }
            }
            catch (Exception e)
            {
                lock (Link.Lock)
                {
                    Link.Fail(LOC.Get("TEXT_FmgReloader_State_Read_Failed", e.Message));
                    Forget();
                }
            }
            finally
            {
                LastPoll = DateTime.Now;
                IsPolling = false;
            }
        });
    }

    /// <summary>
    /// Replaces FMGs in the running game, on a background task. Each one goes into the history.
    /// </summary>
    public void RequestReloadMany(IReadOnlyList<SendItem> items, SendSource source)
    {
        if (items.Count == 0)
            return;

        if (IsReloading)
        {
            Smithbox.LogError(typeof(FmgReloader), LOC.Get("TEXT_FmgReloader_Reload_Busy", items.Count));
            return;
        }

        IsReloading = true;
        var operation = Link.BeginOperation();
        var label = items.Count == 1 ? items[0].Label : LOC.Get("TEXT_FmgReloader_Reload_Many_Name", items.Count);

        Task.Run(() =>
        {
            try
            {
                var results = new List<ReloadResult>();

                lock (Link.Lock)
                {
                    if (!EnsureReady())
                    {
                        LastReload = new(label, ReloadOutcome.Failed, StateMessage, DateTime.Now);
                        return;
                    }

                    foreach (var item in items)
                    {
                        var result = Reload(item);
                        results.Add(result);
                        AddHistory(item, result.Outcome, source);
                    }

                    RestoreGameTexts();
                    Poll();
                }

                LastReload = results.Count == 1 ? results[0] : Summarise(label, results);
            }
            catch (Exception e)
            {
                LastReload = new(label, ReloadOutcome.Failed, e.Message, DateTime.Now);
                Smithbox.LogError(typeof(FmgReloader), $"[Text Editor] In-game reload of {label} failed.", e);
            }
            finally
            {
                operation.Dispose();
                IsReloading = false;
            }
        });
    }

    private static ReloadResult Summarise(string label, List<ReloadResult> results)
    {
        var done = results.Count(r => r.Outcome is ReloadOutcome.Reloaded);
        var missing = results.Where(r => r.Outcome is ReloadOutcome.NotFound).Select(r => r.Label).ToList();
        var failed = results.Count(r => r.Outcome is ReloadOutcome.Failed);

        var message = LOC.Get("TEXT_FmgReloader_Reload_Many_Done", done, results.Count);
        if (missing.Count > 0)
            message += " " + LOC.Get("TEXT_FmgReloader_Reload_Many_Not_Found", string.Join(", ", missing.Take(5)) + (missing.Count > 5 ? ", ..." : ""));
        if (failed > 0)
            message += " " + LOC.Get("TEXT_FmgReloader_Reload_Many_Failed", failed);

        var outcome = done == results.Count ? ReloadOutcome.Reloaded : ReloadOutcome.Failed;
        return new ReloadResult(label, outcome, message, DateTime.Now);
    }

    /// <summary>Whether the reloader may send this container at all (one of the profile's candidates; DS2: a file the text manager loads)</summary>
    public bool IsCandidate(TextContainerWrapper container)
    {
        if (Profile == null || container?.FileEntry == null)
            return false;

        return Profile.Layout is MessageLayout.LooseText
            ? TextIdOf(container.FileEntry.Folder, container.FileEntry.Filename) >= 0
            : Profile.IsCandidate(container.FileEntry.Filename);
    }

    public bool IsInGameLanguage(TextContainerWrapper container) =>
        !string.IsNullOrEmpty(Language) && string.Equals(LanguageOf(container), Language, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// The language folder a container sits in: /msg/engus/item_dlc02.msgbnd.dcx → engus.
    /// DS2 has folders below it: /menu/text/english/talk/m10_02_00_00.fmg → english
    /// </summary>
    public static string LanguageOf(TextContainerWrapper container)
    {
        var folder = (container?.FileEntry?.Folder ?? "").Replace('\\', '/').TrimEnd('/');

        var text = folder.IndexOf("/text/", StringComparison.OrdinalIgnoreCase);
        if (text >= 0)
            return folder[(text + 6)..].Split('/')[0];

        var cut = folder.LastIndexOf('/');
        return cut >= 0 ? folder[(cut + 1)..] : folder;
    }

    #region History

    /// <summary>One FMG sent this session: the latest send of each is kept, newest first</summary>
    public record HistoryEntry(string ContainerPath, int Id, string Label, DateTime At, ReloadOutcome Outcome, SendSource Source);

    private const int HistoryLimit = 50;
    private readonly object HistoryLock = new();
    private List<HistoryEntry> HistoryList = new();

    public volatile IReadOnlyList<HistoryEntry> History = Array.Empty<HistoryEntry>();

    private void AddHistory(SendItem item, ReloadOutcome outcome, SendSource source)
    {
        lock (HistoryLock)
        {
            var list = HistoryList.Where(h => !(h.Id == item.Id && string.Equals(h.ContainerPath, item.ContainerPath, StringComparison.OrdinalIgnoreCase))).ToList();
            list.Insert(0, new HistoryEntry(item.ContainerPath, item.Id, item.Label, DateTime.Now, outcome, source));

            if (list.Count > HistoryLimit)
                list.RemoveRange(HistoryLimit, list.Count - HistoryLimit);

            HistoryList = list;
            History = list;
        }
    }

    public void ClearHistory()
    {
        lock (HistoryLock)
        {
            HistoryList = new();
            History = HistoryList;
        }
    }

    #endregion

    /// <summary>
    /// Disconnects the shared link (other live tools too) and clears what was read
    /// </summary>
    public void Detach()
    {
        Link.Detach();

        lock (Link.Lock)
            Forget();
    }

    #region Attach

    /// <summary>
    /// Connects the link and finds the message repository for this attach. Call with the link's lock held.
    /// </summary>
    private bool EnsureReady()
    {
        if (!Link.EnsureAttached())
        {
            Forget();
            return false;
        }

        if (ResolvedFor == Link.AttachId)
            return RepoGlobal != 0;

        Forget();
        ResolvedFor = Link.AttachId;

        if (!Resolve(out var error))
        {
            SetProblem(error, true);
            return false;
        }

        if (Profile.Layout is MessageLayout.MsgMan)
        {
            Smithbox.Log(typeof(FmgReloader),
                $"[Text Editor] FMG Reloader ({Link.ExeName}): MsgMan global 0x{RepoGlobal:X}, {MsgManSlotCount} slots, " +
                $"allocator global 0x{AllocatorGlobal:X}, language index 0x{LanguageIndexAddr:X} ({string.Join(", ", LanguageFolders)})");
            return true;
        }

        if (Profile.Layout is MessageLayout.LooseText)
        {
            Smithbox.Log(typeof(FmgReloader),
                $"[Text Editor] FMG Reloader ({Link.ExeName}): TextManager global 0x{RepoGlobal:X}, {TextFileIds.Length} files, " +
                $"button swap global 0x{ButtonSwapGlobal:X}, language index 0x{LanguageIndexAddr:X} ({string.Join(", ", LanguageFolders)})");
            return true;
        }

        Smithbox.Log(typeof(FmgReloader),
            $"[Text Editor] FMG Reloader ({Link.ExeName}): MsgRepository global 0x{RepoGlobal:X}, allocator +0x{AllocatorOffset:X}, " +
            $"language index 0x{LanguageIndexAddr:X}, table 0x{LanguageTableAddr:X} ({(LanguageCount == 0 ? "unbounded" : LanguageCount)})");

        return true;
    }

    private void SetProblem(string message, bool failure)
    {
        ProblemIsFailure = failure;
        Problem = message;
    }

    /// <summary>
    /// Forgets what was found for the last attach, and what was read
    /// </summary>
    private void Forget()
    {
        ResolvedFor = -1;
        RepoGlobal = LanguageIndexAddr = LanguageTableAddr = AllocatorGlobal = ButtonSwapGlobal = 0;
        LanguageCount = MsgManSlotCount = 0;
        LanguageFolders = Array.Empty<string>();
        TextFileIds = Array.Empty<int>();
        ReplacedGameTexts.Clear();
        AllocatorOffset = 0;
        Problem = null;
        Replaced.Clear();
        Fmgs = Array.Empty<GameFmg>();
        Language = "";
    }

    /// <summary>Finds this game's addresses for the attach</summary>
    private bool Resolve(out string error) =>
        Profile.Layout switch
        {
            MessageLayout.LooseText => ResolveLooseText(out error),
            MessageLayout.MsgMan => Profile.PointerSize == 4 ? ResolveMsgMan32(out error) : ResolveMsgMan(out error),
            _ => ResolveFd4(out error),
        };

    private nint ReadPointer(nint address) => Profile.PointerSize == 4 ? Link.ReadPtr32(address) : Link.ReadPtr(address);

    /// <summary>
    /// Finds the repository global, the insert's allocator offset and the language index and table in the running exe,
    /// using code shapes shared by ER, NR, AC6, DS3 and SDT (FmgReloadAob probe checks them on each exe)
    /// </summary>
    private bool ResolveFd4(out string error)
    {
        error = "";

        // Repository: the singleton checks whose lea r9 names "MsgRepository" must all read one global
        var names = Link.FindInData(RepositoryName).ToHashSet();
        var globals = new HashSet<nint>();

        foreach (var (at, bytes) in Link.ScanWith(SingletonCheckAob))
        {
            if ((bytes[2] & 0xC7) != 0x05)                       // mov reg,[rip+x]
                continue;

            if (names.Contains(at + 19 + BitConverter.ToInt32(bytes, 15)))
                globals.Add(at + 7 + BitConverter.ToInt32(bytes, 3));
        }

        if (globals.Count != 1)
        {
            error = LOC.Get("TEXT_FmgReloader_State_Version", $"MsgRepository {globals.Count}");
            return false;
        }

        // Insert: through the wrapper; the allocator offset and the fix-up must be in it
        nint insert = 0;
        foreach (var aob in InsertWrapperAobs)
        {
            var hits = Link.Scan(aob);
            if (hits.Count != 1)
                continue;

            var call = hits[0] + aob.Split(' ').Length - 1;
            insert = call + 5 + Link.ReadI32(call + 1);
            break;
        }

        if (insert == 0)
        {
            error = LOC.Get("TEXT_FmgReloader_State_Version", "insert wrapper");
            return false;
        }

        var code = Link.ReadBytes(insert, 0x400);

        // mov rcx,[reg+30h|38h] (ModRM mod=01, reg=rcx), then call [rax+50h]
        var allocAt = -1;
        for (var i = 0; i + 4 <= 0x300 && allocAt < 0; i++)
        {
            if (code[i] == 0x48 && code[i + 1] == 0x8B && (code[i + 2] & 0xF8) == 0x48 && (code[i + 2] & 7) != 4 && code[i + 3] is 0x30 or 0x38)
                allocAt = i;
        }

        if (allocAt < 0 || GameLink.IndexOf(code, "FF 50 50", allocAt, 0x40) < 0 || InsertFixupAobs.All(a => GameLink.IndexOf(code, a, 0, code.Length - 16) < 0))
        {
            error = LOC.Get("TEXT_FmgReloader_State_Version", "insert layout");
            return false;
        }

        // Language: the first msgbnd path build that isn't sellregion's
        nint languageSite = 0;
        foreach (var (at, bytes) in Link.ScanWith(LanguageSiteAob))
        {
            var path = Link.ReadUnicode(at + 21 + BitConverter.ToInt32(bytes, 17), 80);
            if (path.Contains(".msgbnd", StringComparison.OrdinalIgnoreCase) && !path.Contains("sellregion", StringComparison.OrdinalIgnoreCase))
            {
                languageSite = at;
                break;
            }
        }

        if (languageSite == 0)
        {
            error = LOC.Get("TEXT_FmgReloader_State_Version", "language site");
            return false;
        }

        var getter = languageSite + 11 + Link.ReadI32(languageSite + 7);
        var getterBytes = Link.ReadBytes(getter, 0x50);

        // lea rcx,[table]; mov rax,[rcx+rbx*8] (ER, NR, DS3) or [rcx+rax*8] (AC6, no bounds check)
        var lea = GameLink.IndexOf(getterBytes, "48 8D 0D ?? ?? ?? ?? 48 8B 04 D9", 0, 0x40);
        if (lea < 0)
            lea = GameLink.IndexOf(getterBytes, "48 8D 0D ?? ?? ?? ?? 48 8B 04 C1", 0, 0x40);

        if (lea < 0)
        {
            error = LOC.Get("TEXT_FmgReloader_State_Version", "language getter");
            return false;
        }

        var bound = GameLink.IndexOf(getterBytes, "83 F9 ??", 0, 0x10);

        RepoGlobal = globals.First();
        AllocatorOffset = code[allocAt + 3];
        LanguageIndexAddr = languageSite + 6 + Link.ReadI32(languageSite + 2);
        LanguageTableAddr = getter + lea + 7 + BitConverter.ToInt32(getterBytes, lea + 3);
        LanguageCount = bound >= 0 ? getterBytes[bound + 2] : 0;

        return true;
    }

    /// <summary>
    /// DS1R: finds the MsgMan and allocator globals, the slot count, and the language index with the folder of each
    /// language (FmgReloadAob resolve-ds1r does the same on the exe)
    /// </summary>
    private bool ResolveMsgMan(out string error)
    {
        error = "";

        var wrappers = Link.Scan(MsgManWrapperAob);
        if (wrappers.Count != 1)
        {
            error = LOC.Get("TEXT_FmgReloader_State_Version", $"MsgMan {wrappers.Count}");
            return false;
        }

        var wrapper = wrappers[0];
        var insert = wrapper + 0x1D + Link.ReadI32(wrapper + 0x19);
        var code = Link.ReadBytes(insert, 0x80);
        var body = GameLink.IndexOf(code, MsgManInsertAob, 0, 0x30);

        if (body < 0 || GameLink.IndexOf(code, "FF 50 50", body, 0x50) < 0)
        {
            error = LOC.Get("TEXT_FmgReloader_State_Version", "insert layout");
            return false;
        }

        var getters = Link.Scan(MsgManLanguageAob);
        if (getters.Count != 1)
        {
            error = LOC.Get("TEXT_FmgReloader_State_Version", $"language getter {getters.Count}");
            return false;
        }

        // The path getter whose cases are the item msgbnds names the folder of every language
        foreach (var (at, bytes) in Link.ScanWith(MsgManPathAob))
        {
            if (at + 5 + BitConverter.ToInt32(bytes, 1) != getters[0])
                continue;

            var folders = ReadLanguageFolders(at, bytes);
            if (folders.All(f => f == ""))
                continue;

            RepoGlobal = wrapper + 0x18 + Link.ReadI32(wrapper + 0x14);
            AllocatorGlobal = insert + body + 0x2A + BitConverter.ToInt32(code, body + 0x26);
            MsgManSlotCount = BitConverter.ToInt32(code, body + 2);
            LanguageIndexAddr = getters[0] + 0xA + Link.ReadI32(getters[0] + 6);
            LanguageFolders = folders;
            return true;
        }

        error = LOC.Get("TEXT_FmgReloader_State_Version", "language folders");
        return false;
    }

    /// <summary>
    /// The folder of each language index, from the jump table of a path getter: "" for an index without a path of its
    /// own, and for every index when the paths aren't the item msgbnds
    /// </summary>
    private string[] ReadLanguageFolders(nint at, byte[] bytes)
    {
        var imageBase = at + 0x15 + BitConverter.ToInt32(bytes, 0x11);
        var table = Link.ReadBytes(imageBase + BitConverter.ToInt32(bytes, 0x1A), (bytes[7] + 1) * 4);
        var folders = new string[bytes[7] + 1];

        for (var i = 0; i < folders.Length; i++)
        {
            folders[i] = "";

            var target = imageBase + BitConverter.ToInt32(table, i * 4);
            var lea = Link.ReadBytes(target, 7);
            if (lea[0] != 0x48 || lea[1] != 0x8D || lea[2] != 0x1D)             // lea rbx,[path]
                continue;

            folders[i] = ItemFolderOf(Link.ReadUnicode(target + 7 + BitConverter.ToInt32(lea, 3), 80));
        }

        return folders;
    }

    /// <summary>msg:/ENGLISH/item.msgbnd → ENGLISH; "" for any other path</summary>
    private static string ItemFolderOf(string path)
    {
        var parts = path.Split('/');
        return parts.Length == 3 && parts[0] == "msg:" && parts[2] == "item.msgbnd" ? parts[1] : "";
    }

    /// <summary>A language code as the games name their msg folders: three lower-case letters, two upper-case (engUS)</summary>
    private static bool IsLanguageCode(string s) =>
        s.Length == 5 && s.Take(3).All(char.IsAsciiLetterLower) && s.Skip(3).All(char.IsAsciiLetterUpper);

    #endregion

    #region Poll

    /// <summary>
    /// The slot array (FD4: of version 0; not DS2) and the slot count, or 0 when the game hasn't loaded its text yet
    /// </summary>
    private nint SlotArray(out nint repo, out int slotCount)
    {
        slotCount = 0;
        repo = ReadPointer(RepoGlobal);
        if (repo == 0)
            return 0;

        // DS1, DS1R: the slots are part of the object, after one pointer
        if (Profile.Layout is MessageLayout.MsgMan)
        {
            slotCount = MsgManSlotCount;
            return repo + Profile.PointerSize;
        }

        var versions = Link.ReadPtr(repo + VersionArrayOffset);
        var versionCount = Link.ReadI32(repo + VersionCountOffset);
        slotCount = Link.ReadI32(repo + SlotCountOffset);

        if (versions == 0 || versionCount < 1 || slotCount <= 0 || slotCount > 0x10000)
            return 0;

        return Link.ReadPtr(versions);
    }

    /// <summary>The language folder the game uses (engUS; DS1: ENGLISH; DS2: English), or "" when it isn't known yet</summary>
    private string ReadLanguage()
    {
        var index = Link.ReadI32(LanguageIndexAddr);

        if (Profile.Layout is not MessageLayout.Fd4)
            return index >= 0 && index < LanguageFolders.Length ? LanguageFolders[index] : "";

        // AC6's table has no bound (14 languages, then font names), so an entry counts only if it looks like a code
        var language = index >= 0 && index < (LanguageCount > 0 ? LanguageCount : 32) ? Link.ReadUnicode(Link.ReadPtr(LanguageTableAddr + index * 8), 32) : "";
        return IsLanguageCode(language) ? language : "";
    }

    /// <summary>
    /// Reads the game's language and the FMGs it holds
    /// </summary>
    private void Poll()
    {
        Language = ReadLanguage();

        if (Profile.Layout is MessageLayout.LooseText)
        {
            var texts = new List<GameFmg>();

            // A map can unload its text while this reads, so one that can't be read is left out
            var textHeader = new byte[0x14];
            foreach (var slot in ReadTextSlots().OrderBy(s => s.Id))
            {
                if (Link.ReadInto(slot.Fmg, textHeader, textHeader.Length))
                    texts.Add(new GameFmg(slot.Id, BitConverter.ToInt32(textHeader, 0x10), Replaced.TryGetValue(slot.Id, out var sent) && sent == slot.Fmg));
            }

            Fmgs = texts;

            if (texts.Count == 0)
                SetProblem(LOC.Get("TEXT_FmgReloader_State_Not_Loaded"), false);
            else
                Problem = null;

            return;
        }

        var slots = SlotArray(out _, out var slotCount);
        if (slots == 0)
        {
            Fmgs = Array.Empty<GameFmg>();
            SetProblem(LOC.Get("TEXT_FmgReloader_State_Not_Loaded"), false);
            return;
        }

        var pointers = Link.ReadBytes(slots, slotCount * Profile.PointerSize);
        var fmgs = new List<GameFmg>();

        for (var id = 0; id < slotCount; id++)
        {
            var fmg = Profile.PointerSize == 4 ? Pointer32(pointers, id * 4) : (nint)BitConverter.ToInt64(pointers, id * 8);
            if (fmg == 0)
                continue;

            var header = Link.ReadBytes(fmg, 0x14);
            var replaced = Replaced.TryGetValue(id, out var ours) && ours == fmg;
            fmgs.Add(new GameFmg(id, BitConverter.ToInt32(header, 0x10), replaced));
        }

        Fmgs = fmgs;
        Problem = null;
    }

    /// <summary>
    /// The entry ID range of an FMG block in the game: the first group's first ID to the last group's last ID.
    /// Groups follow the header (offset index, first ID, last ID); the group count is at +C.
    /// </summary>
    private (int Min, int Max)? IdRangeOf(nint fmg)
    {
        var groupCount = Link.ReadI32(fmg + 0xC);
        if (groupCount <= 0 || groupCount > 0x100000)
            return null;

        var groups = fmg + Profile.FmgHeaderSize;
        var first = Link.ReadI32(groups + 4);
        var last = Link.ReadI32(groups + (groupCount - 1) * Profile.FmgGroupSize + 8);
        return (first, last);
    }

    #endregion

    #region Reload

    private ReloadResult Reload(SendItem item)
    {
        var bytes = item.Bytes;

        // A little-endian FMG of the game's version: 2 (64-bit string offsets, offset table offset at +18), DS1 and DS2 1
        if (bytes.Length < Profile.FmgHeaderSize || bytes[1] != 0 || bytes[2] != Profile.FmgVersion)
            return new(item.Label, ReloadOutcome.Failed, LOC.Get("TEXT_FmgReloader_Reload_Bad_Format", item.Label, Profile.FmgVersion), DateTime.Now);

        if (Profile.Layout is MessageLayout.LooseText)
            return ReloadLooseText(item);

        var slots = SlotArray(out var repo, out var slotCount);
        if (slots == 0)
            return new(item.Label, ReloadOutcome.Failed, LOC.Get("TEXT_FmgReloader_State_Not_Loaded"), DateTime.Now);

        if (item.Id < 0 || item.Id >= slotCount)
            return new(item.Label, ReloadOutcome.NotFound, LOC.Get("TEXT_FmgReloader_Reload_Out_Of_Range", item.Label, item.Id, slotCount), DateTime.Now);

        var slot = slots + item.Id * Profile.PointerSize;
        var old = ReadPointer(slot);

        // Only FMGs the game loaded are replaced: an empty slot means nothing reads this ID
        if (old == 0)
            return new(item.Label, ReloadOutcome.NotFound, LOC.Get("TEXT_FmgReloader_Reload_Not_Found", item.Label, item.Id), DateTime.Now);

        if (CheckOldFmg(item, old, out var oldSize) is { } problem)
            return problem;

        var allocator = ReadPointer(Profile.Layout is MessageLayout.MsgMan ? AllocatorGlobal : repo + AllocatorOffset);
        if (allocator == 0)
            return new(item.Label, ReloadOutcome.Failed, LOC.Get("TEXT_FmgReloader_Reload_No_Allocator"), DateTime.Now);

        var staging = Link.Alloc(bytes.Length);
        var codeBuffer = Link.Alloc(0x100, executable: true);

        // Freed only once the game's thread is done with them
        var finished = true;

        try
        {
            if (staging == 0 || codeBuffer == 0)
                return new(item.Label, ReloadOutcome.Failed, LOC.Get("TEXT_FmgReloader_Reload_Alloc_Failed"), DateTime.Now);

            Link.WriteBytes(staging, bytes);
            Link.WriteBytes(codeBuffer, Profile.PointerSize == 4
                ? BuildSwapCode32(allocator, staging, bytes.Length, slot)
                : BuildSwapCode(allocator, staging, bytes.Length, slot, Profile.Layout is MessageLayout.Fd4));

            var outcome = Link.RunThread(codeBuffer, 10000, out var exitCode, out var error);

            if (outcome is GameLink.ThreadOutcome.NotStarted)
                return new(item.Label, ReloadOutcome.Failed, LOC.Get("TEXT_FmgReloader_Reload_Thread_Failed", error), DateTime.Now);

            if (outcome is GameLink.ThreadOutcome.TimedOut)
            {
                finished = false;
                return new(item.Label, ReloadOutcome.Failed, LOC.Get("TEXT_FmgReloader_Reload_Timeout"), DateTime.Now);
            }

            if (exitCode == 0)
                return new(item.Label, ReloadOutcome.Failed, LOC.Get("TEXT_FmgReloader_Reload_Game_Alloc_Failed", bytes.Length), DateTime.Now);

            // Read back: the slot holds a new block that starts with the bytes sent (FD4: +18 is now a pointer, DS1: +14)
            var current = ReadPointer(slot);
            var check = current != 0 && current != old ? Link.ReadBytes(current, 0x14) : null;

            if (check == null || !check.AsSpan().SequenceEqual(bytes.AsSpan(0, 0x14)))
                return new(item.Label, ReloadOutcome.Failed, LOC.Get("TEXT_FmgReloader_Reload_Check_Failed", item.Label), DateTime.Now);

            Replaced[item.Id] = current;
            Interlocked.Add(ref keptBytes, Math.Max(0, oldSize));

            Smithbox.Log(typeof(FmgReloader), $"[Text Editor] Reloaded FMG {item.Id} ({item.Label}) in game: {bytes.Length} bytes at 0x{current:X}; kept old block 0x{old:X} ({oldSize} bytes).");
            return new(item.Label, ReloadOutcome.Reloaded, LOC.Get("TEXT_FmgReloader_Reload_Done", item.Label), DateTime.Now);
        }
        finally
        {
            if (finished)
            {
                Link.Free(staging);
                Link.Free(codeBuffer);
            }
        }
    }

    /// <summary>
    /// Why the game's FMG can't be replaced by this one, or null when it can. Identity check: the game's block must cover
    /// some of the same entry IDs as the FMG sent, so a slot that holds a different FMG (an ID shared by two binders, or a
    /// project that doesn't match the running game) is left alone.
    /// </summary>
    private ReloadResult CheckOldFmg(SendItem item, nint old, out int oldSize)
    {
        var header = Link.ReadBytes(old, 0x8);
        oldSize = BitConverter.ToInt32(header, 4);

        if (header[2] != Profile.FmgVersion)
            return new(item.Label, ReloadOutcome.Failed, LOC.Get("TEXT_FmgReloader_Reload_Bad_Slot", item.Label, IdLabel(item.Id)), DateTime.Now);

        if (item.MinId > item.MaxId)
            return null;

        var range = IdRangeOf(old);
        if (range != null && range.Value.Max >= item.MinId && range.Value.Min <= item.MaxId)
            return null;

        var game = range == null ? "?" : $"{range.Value.Min}-{range.Value.Max}";
        return new(item.Label, ReloadOutcome.Failed,
            LOC.Get("TEXT_FmgReloader_Reload_Different_Fmg", item.Label, IdLabel(item.Id), game, $"{item.MinId}-{item.MaxId}"), DateTime.Now);
    }

    /// <summary>
    /// The thread body: block = allocator->Alloc(size, 10h); copy the FMG in; turn +18 into a pointer as the FD4
    /// insert does (<paramref name="fixOffsets"/>; not DS1R, whose offsets stay relative); swap the slot in one store. Returns 1, or 0 when the allocation failed (nothing changed).
    /// The old block is not freed. Copied in Claude/Tools/FmgReloadAob (`code` disassembles it).
    /// </summary>
    private static byte[] BuildSwapCode(nint allocator, nint staging, int size, nint slot, bool fixOffsets)
    {
        var code = new List<byte>();
        void B(params byte[] b) => code.AddRange(b);
        void Imm(long value) => code.AddRange(BitConverter.GetBytes(value));

        B(0x56);                                   // push rsi
        B(0x57);                                   // push rdi
        B(0x48, 0x83, 0xEC, 0x28);                 // sub rsp,28h
        B(0x48, 0xB9); Imm(allocator);             // mov rcx,allocator
        B(0x48, 0x8B, 0x01);                       // mov rax,[rcx]
        B(0x48, 0xBA); Imm(size);                  // mov rdx,size
        B(0x41, 0xB8, 0x10, 0x00, 0x00, 0x00);     // mov r8d,10h
        B(0xFF, 0x50, 0x50);                       // call [rax+50h]
        B(0x48, 0x85, 0xC0);                       // test rax,rax
        B(0x74, (byte)(fixOffsets ? 0x3D : 0x2D)); // je fail
        B(0x48, 0x8B, 0xF8);                       // mov rdi,rax
        B(0x48, 0xBE); Imm(staging);               // mov rsi,staging
        B(0x48, 0xB9); Imm(size);                  // mov rcx,size
        B(0xF3, 0xA4);                             // rep movsb
        if (fixOffsets)
        {
            B(0x48, 0x8B, 0x48, 0x18);             // mov rcx,[rax+18h]
            B(0x48, 0x85, 0xC9);                   // test rcx,rcx
            B(0x74, 0x07);                         // je skip
            B(0x48, 0x03, 0xC8);                   // add rcx,rax
            B(0x48, 0x89, 0x48, 0x18);             // mov [rax+18h],rcx
        }
        B(0x48, 0xB9); Imm(slot);                  // skip: mov rcx,slot
        B(0x48, 0x87, 0x01);                       // xchg [rcx],rax
        B(0xB8, 0x01, 0x00, 0x00, 0x00);           // mov eax,1
        B(0xEB, 0x02);                             // jmp done
        B(0x31, 0xC0);                             // fail: xor eax,eax
        B(0x48, 0x83, 0xC4, 0x28);                 // done: add rsp,28h
        B(0x5F);                                   // pop rdi
        B(0x5E);                                   // pop rsi
        B(0xC3);                                   // ret
        return code.ToArray();
    }

    #endregion
}
