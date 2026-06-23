#if TOOLS
using Godot;
using System;

[Tool]
public partial class Plugin : EditorPlugin
{
	public override void _EnterTree()
	{
		var scene = ResourceLoader.Load("res://addons/world_generator/world_generator.tscn") as PackedScene;

		var dock = new EditorDock();

		dock.AddChild(scene.Instantiate());
		dock.Title = "World Generator";
		dock.DefaultSlot = EditorDock.DockSlot.Bottom;
		dock.AvailableLayouts = EditorDock.DockLayout.Horizontal | EditorDock.DockLayout.Floating;
		AddDock(dock);
	}

	public override void _ExitTree()
	{
		// Clean-up of the plugin goes here.
	}
}
#endif
