using System;
using Godot;

public partial class SpawnCustomer : Button
{
	public override void _Ready()
	{
		this.Pressed += OnPressed;
		this.FocusMode = FocusModeEnum.None;
	}

	private void OnPressed()
	{
		Global.Instance.Main.CustomerManager.SpawnCustomer();
	}
}
