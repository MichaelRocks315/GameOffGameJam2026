using Godot;
using System;

public partial class NavigationPaths : CheckButton
{
	public override void _Ready()
	{
		this.Toggled += OnToggled;
		this.FocusMode = FocusModeEnum.None;
	}

	private void OnToggled(bool toggled)
	{
		Global.Instance.Main.DrawDebugNavigationPaths = toggled;
		Global.Instance.Main.DrawUpdate();
	}
}
