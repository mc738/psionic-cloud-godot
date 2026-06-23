using Godot;
using System;
using psioniccloudgodot.GraphTools;

[Tool]
[GlobalClass]
public partial class GraphSidePanel : VBoxContainer
{
	//private Label m_Label;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//m_Label = GetNode<Label>("Label");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void ShowNodeDetails(NodeView node)
	{
		//m_Label.Text = node.NodeTypeName;
		foreach (var child in GetChildren())
			child.QueueFree();
		
		node.BuildNodeView(this);
	}

	public void ClearNodeDetails()
	{
		foreach (var child in GetChildren())
			child.QueueFree();
	}
}
