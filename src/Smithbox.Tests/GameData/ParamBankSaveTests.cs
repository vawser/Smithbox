using Andre.Formats;
using StudioCore.Application;
using StudioCore.Editors.ParamEditor;
using Xunit.Abstractions;

namespace SmithboxTests.GameData;

/// <summary>
/// Save safety for the Param Editor as a whole (Code Quality Review §7): a project's params are loaded through
/// ParamData.Setup as Smithbox does, one value is changed and saved, and a fresh load of the project must show the
/// change, with every param still present. Catches a save that drops or skips params (§2.1) or loses their types
/// (§2.4). Opt-in, like the other game-data tests (see <see cref="GameDataSource"/>).
/// </summary>
[Trait("Category", "GameData")]
public class ParamBankSaveTests
{
    private readonly ITestOutputHelper _output;

    public ParamBankSaveTests(ITestOutputHelper output) => _output = output;

    public static IEnumerable<object[]> Games() => new[] { "ER", "NR", "AC6", "SDT", "DS3" }.Select(g => new object[] { g });

    [GameDataTheory]
    [MemberData(nameof(Games))]
    public async Task EditedParam_SavesAndLoadsBack(string game)
    {
        var folder = GameDataSource.FolderOf(game);
        if (folder == null)
        {
            _output.WriteLine($"No folder for {game} in the game data file");
            return;
        }

        TestLogging.Init();
        CFG.Current ??= new CFG();

        var projectFolder = Path.Combine(Path.GetTempPath(), "SmithboxParamSave_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(projectFolder);

        try
        {
            // Load, change one value, save
            var first = await LoadProject(game, folder, projectFolder);
            var bank = first.Handler.ParamData.PrimaryBank;
            Assert.NotEmpty(bank.Params);

            var (paramName, rowId, field, newValue) = ChangeOneValue(bank);
            _output.WriteLine($"{game}: {paramName} row {rowId} {field} = {newValue}");

            Assert.True(await bank.Save(), "Save reported failure");

            // A fresh project over the same folder reads the saved params
            var second = await LoadProject(game, folder, projectFolder);
            var reloaded = second.Handler.ParamData.PrimaryBank;

            Assert.Equal(bank.Params.Keys.Order(), reloaded.Params.Keys.Order());

            var row = reloaded.Params[paramName].Rows.First(r => r.ID == rowId);
            Assert.Equal(newValue, row[field]!.Value.Value);

            foreach (var (name, param) in bank.Params)
                Assert.True(param.Rows.Count == reloaded.Params[name].Rows.Count, $"{name}: row count changed on save");
        }
        finally
        {
            Directory.Delete(projectFolder, true);
        }
    }

    /// <summary>
    /// Smithbox reads its assets from AppContext.BaseDirectory/Assets, which only the app's own build output has
    /// (Smithbox.Data copies them there). The folders a param load needs are copied into the test output instead:
    /// about 13 MB of archive dictionaries plus the game's PARAM folder. Files already copied and unchanged are kept.
    /// </summary>
    private static void CopyAssets(string game)
    {
        var target = Path.Combine(AppContext.BaseDirectory, "Assets");

        void CopyFolder(string relative)
        {
            var from = Path.Combine(TestPaths.AssetsFolder, relative);
            if (!Directory.Exists(from))
                return;

            foreach (var file in Directory.EnumerateFiles(from, "*", SearchOption.AllDirectories))
            {
                var to = Path.Combine(target, relative, Path.GetRelativePath(from, file));
                if (File.Exists(to) && File.GetLastWriteTimeUtc(to) >= File.GetLastWriteTimeUtc(file))
                    continue;

                Directory.CreateDirectory(Path.GetDirectoryName(to)!);
                File.Copy(file, to, true);
            }
        }

        CopyFolder("UXM Dictionaries");
        CopyFolder(Path.Combine("PARAM", game));

        foreach (var file in Directory.EnumerateFiles(Path.Combine(TestPaths.AssetsFolder, "PARAM"), "*.json"))
        {
            var to = Path.Combine(target, "PARAM", Path.GetFileName(file));
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            File.Copy(file, to, true);
        }
    }

    private static async Task<ProjectEntry> LoadProject(string game, string dataFolder, string projectFolder)
    {
        CopyAssets(game);
        GameDataSource.CopyOodle(dataFolder);

        var project = new ProjectEntry
        {
            Descriptor = new ProjectDescriptor
            {
                ProjectName = "ParamSaveTest",
                ProjectType = Enum.Parse<ProjectType>(game),
                ProjectPath = projectFolder,
                DataPath = dataFolder
            }
        };

        project.VFS = new ProjectVFS(project);
        project.VFS.Initialize();

        project.Handler = new ProjectEditorHandler(project);
        project.Handler.ParamData = new ParamData(project);
        Assert.True(await project.Handler.ParamData.Setup(), "ParamData.Setup failed");

        return project;
    }

    /// <summary>The first plain number field of the first row with one, set to a different value and marked dirty</summary>
    private static (string Param, int RowId, string Field, object Value) ChangeOneValue(ParamBank bank)
    {
        foreach (var (name, param) in bank.Params.OrderBy(p => p.Key))
        {
            foreach (var row in param.Rows)
            {
                foreach (var column in param.Columns)
                {
                    if (column.Def.BitSize != -1)
                        continue;

                    var cell = row[column];
                    var value = cell.Value;
                    if (value is not (int or uint or short or ushort or sbyte or byte or float))
                        continue;

                    var changed = Convert.ChangeType(Convert.ToDouble(value) == 0 ? 1 : 0, value.GetType());
                    cell.Value = changed;
                    ParamDirtyTracker.MarkDirty(param);

                    return (name, row.ID, column.Def.InternalName, changed);
                }
            }
        }

        throw new InvalidOperationException("No plain number field found in any param");
    }

    /// <summary>
    /// The save crash recovery relies on: with the project's writes redirected, a param save leaves the mod's files
    /// as they were, and the recovered regulation holds the edit.
    /// </summary>
    [GameDataTheory]
    [InlineData("ER")]
    [InlineData("DS3")]
    public async Task RedirectedSave_WritesTheEditToTheRecoveryFolderOnly(string game)
    {
        var folder = GameDataSource.FolderOf(game);
        if (folder == null)
        {
            _output.WriteLine($"No folder for {game} in the game data file");
            return;
        }

        TestLogging.Init();
        CFG.Current ??= new CFG();

        var projectFolder = Path.Combine(Path.GetTempPath(), "SmithboxRecovery_" + Guid.NewGuid().ToString("N"));
        var recovery = Path.Combine(projectFolder, ".recovery", "now");
        Directory.CreateDirectory(recovery);

        try
        {
            // A mod that already has saved params
            var project = await LoadProject(game, folder, projectFolder);
            var bank = project.Handler.ParamData.PrimaryBank;
            ChangeOneValue(bank);
            Assert.True(await bank.Save(), "Save reported failure");

            var before = Directory.GetFiles(projectFolder, "*", SearchOption.AllDirectories)
                .ToDictionary(f => f, f => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(f))));
            Assert.NotEmpty(before);

            var (paramName, rowId, field, newValue) = ChangeOneValue(bank);

            ((Andre.IO.VFS.RealVirtualFileSystem)project.VFS.ProjectFS).RedirectWrites(recovery);
            Assert.True(await bank.Save(), "Redirected save reported failure");
            Assert.False(bank.IsDirty());

            var after = Directory.GetFiles(projectFolder, "*", SearchOption.AllDirectories)
                .Where(f => !f.StartsWith(recovery)).ToList();
            Assert.Equal(before.Keys.Order(), after.Order());
            foreach (var (file, hash) in before)
                Assert.Equal(hash, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(file))));

            var recovered = await LoadProject(game, folder, recovery);
            var row = recovered.Handler.ParamData.PrimaryBank.Params[paramName].Rows.First(r => r.ID == rowId);
            Assert.Equal(newValue, row[field]!.Value.Value);
        }
        finally
        {
            Directory.Delete(projectFolder, true);
        }
    }
}
