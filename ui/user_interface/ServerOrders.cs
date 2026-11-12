using System;
using System.Linq;
using Godot;

public partial class ServerOrders : Button
{
	public override void _Ready()
	{
		this.Pressed += OnPressed;
		this.FocusMode = FocusModeEnum.None;
	}

	private void OnPressed()
	{
		var playables = GetTree().GetNodesInGroup(Global.NodeGroup.Playable.ToString()).OfType<Playable>().ToList();
		foreach (Playable character in playables)
		{
			character.OrderServed = true;
		}
	}
}
