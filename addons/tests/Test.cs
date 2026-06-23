using Godot;
using System;
using psioniccloudgodot.GraphTools;


[Tool]
[GlobalClass]
public partial class Test : Control
{
	private GraphContextMenu m_ContextMenu;


	public override void _EnterTree()
	{
		base._EnterTree();
		GD.Print("Enter tree");
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GD.Print("Hello!");
		m_ContextMenu = new GraphContextMenu();
		AddChild(m_ContextMenu);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void ShowContextMenu()
	{
		GD.Print("Show context menu");
		m_ContextMenu.Popup(new Rect2I((Vector2I)GetViewport().GetMousePosition(), Vector2I.Zero));
	}
}
