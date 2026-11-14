using System;
using Godot;

public partial class AttackBox : Area2D
{
	public CollisionShape2D Circle { get; private set; }
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Circle = GetNode<CollisionShape2D>("%Collision");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
