#if TOOLS
using Godot;
using System;
using psioniccloudgodot.GraphTools;

[Tool]
public partial class tests : EditorPlugin
{
    public override void _EnterTree()
    {
        var scene = ResourceLoader.Load("res://addons/tests/test.tscn") as PackedScene;

        var dock = new EditorDock();

        //GD.Print(PsionicCloud.WorldGenerator.Say.hello("Hello From F#"));
        
        dock.AddChild(scene.Instantiate());
        dock.Title = "Test";
        dock.DefaultSlot = EditorDock.DockSlot.Bottom;
        dock.AvailableLayouts = EditorDock.DockLayout.Horizontal | EditorDock.DockLayout.Floating;
        AddDock(dock);
    }

    public override void _ExitTree()
    {
        // Clean-up of the plugin goes here.
    }

    public void ShowContextMenu()
    {
        
    }
}
#endif