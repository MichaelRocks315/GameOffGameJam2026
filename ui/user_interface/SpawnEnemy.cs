using System;
using Godot;

public partial class SpawnEnemy : Button
{
	public override void _Ready()
	{
		this.Pressed += OnPressed;
		this.FocusMode = FocusModeEnum.None;
	}

	private void OnPressed()
	{
		Global.Instance.Main.EnemyManager.SpawnEnemy();
	}
}
