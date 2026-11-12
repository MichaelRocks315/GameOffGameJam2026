using System;
using Godot;

public partial class CustomerSpawn : Node2D
{
	public Sprite2D DebugSprite { get; private set; }
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AddToGroup(Global.NodeGroup.CustomerSpawn.ToString());

		DebugSprite = GetNode<Sprite2D>("%DebugSprite");
		DebugSprite.Visible = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
