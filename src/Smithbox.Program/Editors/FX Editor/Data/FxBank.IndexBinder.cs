using SoulsFormats;
using StudioCore.Editors.MetadataEditor;

namespace StudioCore.Editors.FxEditor;

public partial class FxBank
{
    /// <summary>
    /// Adds one binder to the index without indexing the rest again, so unsaved edits stay (FX Merge's Add Binder,
    /// FX Merge Plan §4). Main thread, once indexing has finished. Effects whose id the bank has: the binder becomes
    /// one of their stored binders when its copy is the same content (it already holds the file), else it's reported
    /// and left out (the save doesn't touch that file). New ids become entries stored in this binder; its textures,
    /// models, animations and tables join the indexes. Returns what was left out.
    /// </summary>
    public List<string> IndexBinder(FileDictionaryEntry binder)
    {
        var problems = new List<string>();
        if (!FS.FileExists(binder.Path))
        {
            problems.Add(binder.Path);
            return problems;
        }

        bool dlse = IsFfx;
        var reader = FxBinderIndex.Open(FS.ReadFileOrThrow(binder.Path), dlse);
        var sorted = FxBinderIndex.Classify(reader, EffectExtension);
        var lists = sorted.Where(f => f.Kind == FxBinderFileKind.ResourceList)
            .GroupBy(f => f.Key, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First().Header, StringComparer.OrdinalIgnoreCase);

        var aliases = new Dictionary<int, string>();
        if (Project.Handler.ProjectData?.Aliases != null
            && Project.Handler.ProjectData.Aliases.TryGetValue(ProjectAliasType.Particles, out var particles))
            foreach (var a in particles)
                if (int.TryParse(a.ID, out var aid))
                    aliases[aid] = a.Name;

        // The game has no such binder (else it wouldn't be missing), so its effects compare as Added
        bool inGame = Project.VFS.VanillaFS.FileExists(binder.Path);

        foreach (var f in sorted)
        {
            Dictionary<string, List<FxBinderRef>> resources = null;
            switch (f.Kind)
            {
                case FxBinderFileKind.EffectTable:
                    HasEffectTable = true;
                    if (!TableBinders.Contains(binder))
                        TableBinders.Add(binder);
                    continue;
                case FxBinderFileKind.Texture: resources = Textures; break;
                case FxBinderFileKind.Animation: resources = Animations; break;
                case FxBinderFileKind.Model: resources = Models; break;
                case FxBinderFileKind.Effect: break;
                default: continue;
            }
            if (resources != null)
            {
                if (!resources.TryGetValue(f.Key, out var list))
                    resources[f.Key] = list = new();
                list.Add(new FxBinderRef(binder, f.Name));
                continue;
            }

            var bytes = reader.ReadFile(f.Header).ToArray();
            var where = new FxBinderRef(binder, f.Name);

            if (Entries.TryGetValue(f.Id, out var existing) || Deleted.Any(d => d.Id == f.Id))
            {
                // The same content as a version of the bank's: the binder holds that version now
                var same = existing?.AllVersions.FirstOrDefault(v => CurrentBytes(v) is { } b && b.AsSpan().SequenceEqual(bytes));
                if (same == null)
                {
                    problems.Add($"f{f.Id}");
                    continue;
                }
                if (!same.Binders.Any(b => b.Binder.Path.Equals(binder.Path, StringComparison.OrdinalIgnoreCase)))
                    same.Binders = same.Binders.Append(where).OrderBy(b => b.Binder.Path, StringComparer.OrdinalIgnoreCase).ToList();
                same.OnDisk[binder.Path] = where;
                continue;
            }

            var stem = Path.GetFileNameWithoutExtension(f.Name.Replace('\\', '/'));
            var entry = new FxEntry
            {
                Id = f.Id,
                Alias = aliases.GetValueOrDefault(f.Id, ""),
                NameStem = dlse ? stem : null,
                Packed = Pack(bytes),
                PackedLength = bytes.Length,
                Vanilla = inGame ? FxVanillaState.Same : FxVanillaState.Added,
            };
            entry.Binders.Add(where);
            entry.OnDisk[binder.Path] = where;
            if (lists.TryGetValue(stem, out var listHeader))
                entry.ResourceList = reader.ReadFile(listHeader).ToArray();
            Entries[f.Id] = entry;
        }

        Version++;
        ResourceVersion++;
        return problems;
    }
}
