using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.SoundEditor;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// Read tools for the Sound Editor, P7 of Claude/Documentation/MCP Analysis.md §11: the sound banks (FSB / FSB
/// binders for FMOD games, .bnk for Wwise games), their sounds and events, the sound search, and export to a file.
/// Replace is left out while the Sound Editor's own Replace Sound is turned off.
/// </summary>
[McpServerToolType]
public static class McpSoundTools
{
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromMinutes(2);

    [McpServerTool(Name = "list_sound_banks", Title = "List sound banks", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the sound banks (FMOD .fsb / sound binders, or Wwise .bnk): name, group, language, kind, " +
                 "alias, whether the project has its own copy, and the sound count once read.")]
    public static Task<string> ListSoundBanks(
        [Description("Optional: only names, groups or aliases containing this text.")] string filter = null,
        [Description("Skip this many. Default 0.")] int offset = 0,
        [Description("At most this many. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var data = RequireSoundData(RequireProject());
            var f = filter?.Trim();
            var banks = data.Containers.Where(c => string.IsNullOrEmpty(f)
                                                   || c.Name.Contains(f, StringComparison.OrdinalIgnoreCase)
                                                   || (c.Group ?? "").Contains(f, StringComparison.OrdinalIgnoreCase)
                                                   || (c.FileAlias ?? "").Contains(f, StringComparison.OrdinalIgnoreCase)).ToList();

            return ToJson(new
            {
                middleware = data.Middleware.ToString(),
                total = banks.Count,
                offset,
                banks = banks.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000)).Select(c => new
                {
                    name = c.Name,
                    path = c.Path,
                    group = c.Group,
                    language = string.IsNullOrEmpty(c.Language) ? null : c.Language,
                    kind = c.Kind.ToString(),
                    alias = string.IsNullOrEmpty(c.FileAlias) ? null : c.FileAlias,
                    inProject = c.InProject ? true : (bool?)null,
                    sounds = c.State == SoundLoadState.Loaded ? c.Entries.Count : (int?)null
                })
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_sound_bank", Title = "Read a sound bank", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Reads a sound bank: its sounds (index, media ID, name, length, channels, sample rate, codec, " +
                 "streamed, sound ID and alias, the events that play it) and its events.")]
    public static Task<string> GetSoundBank(
        [Description("Bank name or path from list_sound_banks. Wwise banks in several languages need the path.")] string bank,
        [Description("Optional: only sounds and events whose name, ID or alias contains this text.")] string filter = null,
        [Description("Skip this many sounds. Default 0.")] int offset = 0,
        [Description("At most this many sounds (and events). Default 200.")] int limit = 200,
        CancellationToken cancellationToken = default)
    {
        var f = filter?.Trim();

        return WithBank(bank, c =>
        {
            bool Match(params string[] values) => string.IsNullOrEmpty(f) || values.Any(v => v != null && v.Contains(f, StringComparison.OrdinalIgnoreCase));

            var sounds = c.Entries.Where(e => Match(e.DisplayName, e.MediaId.ToString(), e.SoundId, e.Alias, e.SourceFile)).ToList();
            var events = c.Events.Where(e => Match(e.DisplayName, e.Id.ToString(), e.SoundId, e.Alias)).ToList();
            var take = Math.Clamp(limit, 1, 1000);

            return ToJson(new
            {
                bank = c.Name,
                path = c.Path,
                format = string.IsNullOrEmpty(c.FormatInfo) ? null : c.FormatInfo,
                soundCount = sounds.Count,
                offset,
                sounds = sounds.Skip(Math.Max(0, offset)).Take(take).Select(e => new
                {
                    index = e.Index,
                    mediaId = e.MediaId != 0 ? e.MediaId : (uint?)null,
                    name = e.DisplayName,
                    seconds = Math.Round(e.BestSeconds, 3),
                    channels = e.Channels,
                    sampleRate = e.SampleRate,
                    codec = string.IsNullOrEmpty(e.Codec) ? null : e.Codec,
                    streamed = e.IsStreamed ? true : (bool?)null,
                    sound = e.SoundId == null ? null : $"{e.SoundType}{e.SoundId}",
                    alias = e.Alias,
                    empty = e.IsEmpty ? true : (bool?)null,
                    playedBy = e.PlayedBy.Count > 0 ? e.PlayedBy.Take(8).Select(p => p.DisplayName) : null,
                    status = c.EntryStatus(e) is var s && s != Editors.Common.VanillaStatus.Unchanged && s != Editors.Common.VanillaStatus.None ? s.ToString() : null
                }),
                eventCount = events.Count,
                events = events.Take(take).Select(e => new
                {
                    id = e.Id,
                    name = e.DisplayName,
                    sound = e.SoundId == null ? null : $"{e.SoundType}{e.SoundId}",
                    alias = e.Alias,
                    actions = e.ActionSummary,
                    sounds = e.Entries.Count > 0 ? e.Entries.Take(8).Select(x => x.Index) : null
                })
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "search_sounds", Title = "Search sounds", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Finds the sound events for a sound ID (806100, s000806100, Play_s000806100), a Sounds alias name, or " +
                 "part of an event name, and the banks they are in, as the Sound Editor's search does. The first search " +
                 "builds the index, which can take a while.")]
    public static Task<string> SearchSounds(
        [Description("Sound ID, event name or alias text.")] string text,
        [Description("At most this many. Default 100.")] int limit = 100,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw Error("Search text is required.");

        return McpMainThread.RunUntil<string>(() =>
        {
            var data = RequireSoundData(RequireProject());
            data.Index.EnsureBuilt();

            return () =>
            {
                if (data.Index.Error != null)
                    throw Error($"The sound index could not be built: {data.Index.Error}");

                if (!data.Index.IsBuilt)
                    return McpPoll<string>.Wait("Building the sound index");

                var matches = data.Index.Search(text, Math.Clamp(limit, 1, 500));

                return McpPoll<string>.Done(ToJson(new
                {
                    text,
                    count = matches.Count,
                    matches = matches.Select(m => new
                    {
                        eventName = m.EventName,
                        eventId = m.EventId != 0 ? m.EventId : (uint?)null,
                        sound = m.SoundId == null ? null : $"{m.SoundType}{m.SoundId}",
                        bank = m.Container.Name,
                        bankPath = m.Container.Path,
                        alias = string.IsNullOrEmpty(m.Container.FileAlias) ? null : m.Container.FileAlias
                    })
                }));
            };
        }, LoadTimeout, "The sound index is still being built. Try again in a moment.", cancellationToken: cancellationToken);
    }

    [McpServerTool(Name = "export_sound", Title = "Export a sound to a file", Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Writes one sound of a bank to a file: wav (decoded with vgmstream, which ships with Smithbox) or wem " +
                 "(the Wwise data as it is; Wwise banks only). Returns the file written. Needs Allow file access.")]
    public static async Task<string> ExportSound(
        [Description("Bank name or path, as get_sound_bank takes.")] string bank,
        [Description("The sound: its index, media ID or name from get_sound_bank.")] string sound,
        [Description("The folder to write to (the file is named after the sound), or a full file path.")] string path,
        [Description("wav (default) or wem.")] string format = "wav",
        CancellationToken cancellationToken = default)
    {
        RequireFileAccessAllowed();

        if (string.IsNullOrWhiteSpace(path))
            throw Error("A path is required: a folder, or a file path.");

        var fmt = format?.Trim().ToLowerInvariant() switch
        {
            null or "" or "wav" => SoundExportFormat.Wav,
            "wem" => SoundExportFormat.Wem,
            _ => throw Error("format must be wav or wem.")
        };

        SoundEntry entry = null;
        await WithBank(bank, c =>
        {
            var t = sound?.Trim() ?? throw Error("A sound is required. Use get_sound_bank.");
            entry = c.Entries.FirstOrDefault(e => e.DisplayName.Equals(t, StringComparison.OrdinalIgnoreCase))
                    ?? (uint.TryParse(t, out var id) ? c.Entries.FirstOrDefault(e => e.MediaId != 0 && e.MediaId == id) ?? c.Entries.FirstOrDefault(e => e.Index == id) : null)
                    ?? throw Error($"{c.Name} has no sound '{t}'. Use get_sound_bank.");

            if (!SoundExportJob.CanExport(entry, fmt))
                throw Error(fmt == SoundExportFormat.Wem ? "Only Wwise sounds can be exported as wem." : $"{entry.DisplayName} has no audio to export.");

            if (fmt == SoundExportFormat.Wav && !VgmstreamCli.IsAvailable)
                throw Error("vgmstream isn't installed with this Smithbox, so wav can't be decoded. Use wem.");

            return "";
        }, cancellationToken);

        var target = path.Trim();
        var extension = fmt == SoundExportFormat.Wav ? ".wav" : ".wem";
        var file = Directory.Exists(target) ? Path.Combine(target, SoundExportJob.FileStem(entry) + extension) : target;

        var folder = Path.GetDirectoryName(Path.GetFullPath(file));
        if (folder == null || !Directory.Exists(folder))
            throw Error($"The folder '{folder}' doesn't exist.");

        await Task.Run(() =>
        {
            try
            {
                if (fmt == SoundExportFormat.Wem)
                    ConfigFiles.WriteBytes(file, entry.Source.ReadBytes?.Invoke() ?? throw new InvalidOperationException("The sound's data could not be read."));
                else
                    VgmstreamCli.DecodeToFile(entry.Source, file);
            }
            catch (Exception e)
            {
                throw Error($"{entry.DisplayName} could not be exported: {e.Message}");
            }
        }, cancellationToken);

        if (!File.Exists(file))
            throw Error($"{entry.DisplayName} could not be exported. Check get_recent_logs.");

        return ToJson(new { bank = entry.Container.Name, sound = entry.DisplayName, written = Path.GetFullPath(file), bytes = new FileInfo(file).Length });
    }

    #region Helpers
    private static SoundData RequireSoundData(ProjectEntry project)
    {
        if (project.Handler?.SoundEditor == null || project.Handler.SoundData == null)
            throw Error("The Sound Editor is not enabled for this project.");

        return project.Handler.SoundData;
    }

    /// <summary>Reads the bank (BeginLoad, polled) and runs body on it, on the main thread</summary>
    private static Task<string> WithBank(string bank, Func<SoundContainer, string> body, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(bank))
            throw Error("A bank is required. Use list_sound_banks.");

        return McpMainThread.RunUntil<string>(() =>
        {
            var data = RequireSoundData(RequireProject());
            var c = FindBank(data, bank.Trim());
            c.BeginLoad();

            return () => c.State switch
            {
                SoundLoadState.Loaded => McpPoll<string>.Done(body(c)),
                SoundLoadState.Failed => throw Error($"{c.Name} could not be read: {c.Error}"),
                _ => McpPoll<string>.Wait($"Reading {c.Name}")
            };
        }, LoadTimeout, "The sound bank is still being read. Try again in a moment.", cancellationToken: ct);
    }

    private static SoundContainer FindBank(SoundData data, string bank)
    {
        var wanted = bank.Replace('\\', '/');
        var byPath = data.Containers.FirstOrDefault(c => string.Equals(c.Path?.TrimStart('/'), wanted.TrimStart('/'), StringComparison.OrdinalIgnoreCase));
        if (byPath != null)
            return byPath;

        var byName = data.Containers.Where(c => c.Name.Equals(wanted, StringComparison.OrdinalIgnoreCase)
                                                || Path.GetFileName(c.Path ?? "").Equals(wanted, StringComparison.OrdinalIgnoreCase)).ToList();

        return byName.Count switch
        {
            1 => byName[0],
            0 => throw Error($"No sound bank '{bank}'. Use list_sound_banks."),
            _ => throw Error($"'{bank}' matches {byName.Count} banks; give the path: {string.Join(", ", byName.Take(8).Select(c => c.Path))}")
        };
    }
    #endregion
}
