using Godot;
using System;

public partial class BarDoor : AnimatedSprite2D
{

	private Area2D hitbox;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		hitbox = GetNode<Area2D>("%Area2D");
		hitbox.BodyEntered += OpenDoor;
		hitbox.BodyExited += CloseDoor;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OpenDoor(Node2D body)
	{
		Play("open");
	}

	public void CloseDoor(Node2D body)
	{
		Play("close");
	}
}
