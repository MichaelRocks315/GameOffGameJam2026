using System;
using Godot;
using ui.user_interface;

public partial class Unpause : Button
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.Pressed += OnPressed;
	}

	private void OnPressed()
	{
		UserInterface.Instance.Unpause();
	}
}
