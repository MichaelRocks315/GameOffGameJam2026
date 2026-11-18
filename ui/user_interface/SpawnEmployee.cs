using System;
using Godot;

public partial class SpawnEmployee : Button
{
	public override void _Ready()
	{
		this.Pressed += OnPressed;
		this.FocusMode = FocusModeEnum.None;
	}

	private void OnPressed()
	{
		Global.Instance.Main.WorkstationManager.SpawnEmployee();
	}
}
