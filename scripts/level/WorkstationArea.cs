using System;
using Godot;

public partial class WorkstationArea : Area2D
{
	public CollisionShape2D StandingCircle;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		StandingCircle = GetNode<CollisionShape2D>("%StandingCircle");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
