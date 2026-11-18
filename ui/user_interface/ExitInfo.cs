using System;
using Godot;

public partial class ExitInfo : CheckButton
{
	public override void _Ready()
	{
		this.Toggled += OnToggled;
		this.FocusMode = FocusModeEnum.None;
	}

	private void OnToggled(bool toggled)
	{
		foreach (Exit exit in Global.Instance.Main.CustomerManager.Exits)
		{
			exit.DebugSprite.Visible = toggled;
		}
	}
}
