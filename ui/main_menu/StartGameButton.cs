using System;
using Godot;

public partial class StartGameButton : Button
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.Pressed += OnPressed;
		GrabFocus();
	}

	private void OnPressed()
	{
		GetTree().ChangeSceneToFile("res://scenes/main.tscn");
	}
}
