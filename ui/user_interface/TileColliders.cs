using System;
using Godot;

public partial class TileColliders : CheckButton
{
	public override void _Ready()
	{
		this.Toggled += OnToggled;
		this.FocusMode = FocusModeEnum.None;
	}

	private void OnToggled(bool toggled)
	{
		Global.Instance.Main.DrawPlayableArea = toggled;
		Global.Instance.Main.DrawUpdate();
	}
}
