using StudioCore.Application;
using StudioCore.Editors.TextEditor;
using System.Text;
using System.Text.Json;

namespace SmithboxTests;

/// <summary>
///     Runs the Text Editor's FMG naming (display name, internal name, grouping, DLC grouping) over every game, each
///     kind of text container, and the IDs of every game's enum for that kind, and compares the names and what was
///     logged with Golden/TextUtils.golden.txt.
/// </summary>
public class TextUtilsGoldenTests
{
    // A container of each kind, as the path substring the Text Editor tells them apart by, and one of none
    private static readonly (string Kind, string Path)[] Containers =
    [
        ("Item", "/msg/engus/item.msgbnd.dcx"),
        ("Menu", "/msg/engus/menu.msgbnd.dcx"),
        ("Sample", "/msg/engus/sample.msgbnd.dcx"),
        ("NgWord", "/msg/engus/ngword.msgbnd.dcx"),
        ("SellRegion", "/msg/engus/sellregion.msgbnd.dcx"),
        ("Other", "/msg/engus/other.msgbnd.dcx"),
    ];

    private static readonly int[] UndefinedIds = [-1, 999999];

    /// <summary>The IDs of every *_MsgBndID_* enum of the kind, from all games, in order</summary>
    private static IEnumerable<int> IdsOfKind(string kind)
    {
        var enums = typeof(TextUtils).Assembly.GetTypes()
            .Where(t => t.IsEnum && t.Name.StartsWith(kind + "_MsgBndID_", StringComparison.Ordinal));

        return enums.SelectMany(e => Enum.GetValues(e).Cast<object>().Select(Convert.ToInt32))
            .Concat(UndefinedIds)
            .Distinct()
            .Order();
    }

    private static string Render()
    {
        TestLogging.Init();
        TestLogging.Take();

        var text = new StringBuilder();

        foreach (var type in Enum.GetValues<ProjectType>())
        {
            text.Append("## ").Append(type).Append('\n');

            var project = TestProjects.Of(type);

            foreach (var (kind, path) in Containers)
            {
                var info = new TextContainerWrapper(project)
                {
                    FileEntry = new FileDictionaryEntry { Path = path, Folder = "/msg/engus", Filename = kind, Extension = "msgbnd", Archive = "data0" }
                };

                foreach (var id in kind == "Other" ? UndefinedIds : IdsOfKind(kind))
                {
                    var fmgName = $"fmg{id}";

                    var display = TextUtils.GetFmgDisplayName(project, info, id, fmgName);
                    var internalName = TextUtils.GetFmgInternalName(project, info, id, fmgName);
                    var grouping = TextUtils.GetFmgGrouping(project, info, id, fmgName);
                    var dlc = TextUtils.GetFmgDlcGrouping(project, info, id, fmgName);
                    var logged = TestLogging.Take();

                    text.Append($"{kind} {id} => {display} | {internalName} | {grouping} | {dlc}");

                    if (logged.Count > 0)
                        text.Append("  ## ").Append(string.Join("; ", logged));

                    text.Append('\n');
                }
            }
        }

        return text.ToString();
    }

    [Fact]
    public void TextUtilsGolden_MatchesTheRecordedNames()
    {
        Golden.Verify("TextUtils", Render());
    }

    /// <summary>
    ///     Every FMG in the DS2 file dictionaries has a name and the grouping of the Container List header it goes under.
    ///     DS2 names its FMGs by file, so the golden test, which goes by ID, doesn't cover them.
    /// </summary>
    [Theory]
    [InlineData(ProjectType.DS2)]
    [InlineData(ProjectType.DS2S)]
    public void Ds2Fmgs_AreNamedByFile(ProjectType type)
    {
        var project = TestProjects.Of(type);
        var file = Path.Combine(TestPaths.AssetsFolder, "File Dictionaries", project.Profile.FileDictionaryName);

        using var json = JsonDocument.Parse(File.ReadAllText(file));

        var checkedFiles = 0;

        foreach (var entry in json.RootElement.GetProperty("Entries").EnumerateArray())
        {
            if (entry.GetProperty("Extension").GetString() != "fmg")
                continue;

            var path = entry.GetProperty("Path").GetString()!;
            var name = entry.GetProperty("Filename").GetString()!;
            var info = new TextContainerWrapper(project)
            {
                FileEntry = new FileDictionaryEntry { Path = path, Filename = name, Extension = "fmg" }
            };

            var expected = name == "charaname" ? "Common"
                : path.Contains("/bloodmes/") ? "Blood Message"
                : path.Contains("/talk/") ? "Talk"
                : "Common";

            Assert.Equal((path, expected), (path, TextUtils.GetFmgGrouping(project, info, -1, name)));
            Assert.Equal((path, ""), (path, TextUtils.GetFmgDlcGrouping(project, info, -1, name)));

            // A display name equal to the filename means the enums don't list the file
            var display = TextUtils.GetFmgDisplayName(project, info, -1, name);
            Assert.NotEqual((path, name), (path, display));
            Assert.NotEqual((path, "Unknown"), (path, display));

            checkedFiles++;
        }

        Assert.True(checkedFiles > 600, $"Only {checkedFiles} FMGs found in {file}");
    }

    [Fact]
    public void Ds2Fmgs_AFileTheEnumsDoNotListIsStillGrouped()
    {
        var project = TestProjects.Of(ProjectType.DS2S);
        var info = new TextContainerWrapper(project)
        {
            FileEntry = new FileDictionaryEntry { Path = "/menu/text/english/talk/m99_00_00_00.fmg", Filename = "m99_00_00_00", Extension = "fmg" }
        };

        Assert.Equal("Talk", TextUtils.GetFmgGrouping(project, info, -1, "m99_00_00_00"));
        Assert.Equal("m99_00_00_00", TextUtils.GetFmgDisplayName(project, info, -1, "m99_00_00_00"));
    }
}
