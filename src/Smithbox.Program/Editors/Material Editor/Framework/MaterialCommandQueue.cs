using StudioCore.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudioCore.Editors.MaterialEditor;

public class MaterialCommandQueue
{
    public MaterialEditorScreen Editor;
    public ProjectEntry Project;

    public bool DoFocus = false;
    public MaterialCommandQueue(MaterialEditorScreen editor, ProjectEntry project)
    {
        Editor = editor;
        Project = project;
    }

    public void Parse(string[] initcmd)
    {
        var activeView = Editor.ViewHandler.ActiveView;

        // Parse select commands
        if (initcmd != null && initcmd.Length > 1)
        {
            if (initcmd[0] == "select" && activeView != null)
            {
                var bank = Project.Handler.MaterialData.PrimaryBank;
                // material/select/{path}[/{MTD|MATBIN}]: the kind picks between an MTD and a MATBIN of the same name
                var reference = initcmd.Length > 2 && Enum.TryParse(initcmd[2], out MaterialSourceType type)
                    ? bank.FindReference(type, Path.GetFileNameWithoutExtension(initcmd[1].Replace('\\', Path.DirectorySeparatorChar)))
                        ?? bank.FindReference(initcmd[1])
                    : bank.FindReference(initcmd[1]);

                if (reference != null)
                {
                    activeView.Selection.JumpTo(bank, reference);
                }
            }
        }
    }
}
