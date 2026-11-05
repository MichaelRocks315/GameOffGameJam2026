using System;
using Godot;

public partial class PossessingStateLabel : Label
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.Text = "Possessing";
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Player player = Global.Instance.Player;
		if (player is not null) AddThemeColorOverride("font_color", player.IsPossessing() ? Colors.Green : Colors.Red);
	}
}
