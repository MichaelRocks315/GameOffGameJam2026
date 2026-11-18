using System;
using game.ui.user_interface;
using Godot;

public partial class Score : HSlider
{

	string nodeName;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		nodeName = this.Name;
		ValueChanged += OnValueChanged;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnValueChanged(double value)
	{
		if (nodeName == "Likes")
		{
			UserInterface.Instance.Hud.Likes = ((int)value);
		}
		if (nodeName == "Dislikes")
		{
			UserInterface.Instance.Hud.Dislikes = ((int)value);
		}
		UserInterface.Instance.Hud.updateHUDHealth();

	}
}
