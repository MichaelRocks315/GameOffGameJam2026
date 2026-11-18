using System;
using Godot;

public partial class SpawnInfo : CheckButton
{
	public override void _Ready()
	{
		this.Toggled += OnToggled;
		this.FocusMode = FocusModeEnum.None;
	}

	private void OnToggled(bool toggled)
	{
		foreach (Spawn spawn in Global.Instance.Main.CustomerManager.Spawns)
		{
			spawn.DebugSprite.Visible = toggled;
		}

		foreach (Spawn spawn in Global.Instance.Main.WorkstationManager.Spawns)
		{
			spawn.DebugSprite.Visible = toggled;
		}
	}
}
