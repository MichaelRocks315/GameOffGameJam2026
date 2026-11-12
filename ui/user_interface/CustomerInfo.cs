using System;
using Godot;

public partial class CustomerInfo : CheckButton
{
	public override void _Ready()
	{
		this.Toggled += OnToggled;
		this.FocusMode = FocusModeEnum.None;
	}

	private void OnToggled(bool toggled)
	{
		foreach (CustomerStation station in Global.Instance.Main.CustomerManager.Stations)
		{
			station.DebugSprite.Visible = toggled;
		}

		foreach (CustomerSpawn spawn in Global.Instance.Main.CustomerManager.Spawns)
		{
			spawn.DebugSprite.Visible = toggled;
		}
	}
}
