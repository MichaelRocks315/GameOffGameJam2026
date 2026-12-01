using System;
using game.ui.user_interface;
using Godot;

public partial class TutorialButton : Button
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.Pressed += OnPressed;
	}

	private void OnPressed()
	{
		UserInterface.Instance.Show();
		GetTree().ChangeSceneToFile("res://scenes/Tutorial.tscn");
	}
}
