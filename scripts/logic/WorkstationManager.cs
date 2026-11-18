using System;
using System.Collections.Generic;
using System.Linq;
using game.ui.user_interface;
using Godot;

public partial class WorkstationManager : Node
{
	public List<Workstation> WorkStations { get; private set; }
	private PackedScene workstation = GD.Load<PackedScene>("res://scenes/workstation.tscn");
	private int BurgerCount = 0;

	public override void _Ready()
	{
		// register
		WorkStations = GetTree().GetNodesInGroup("Workstation").OfType<Workstation>().ToList();
	}

	public override void _Process(double delta)
	{
		// foreach(Workstation WStation in WorkStations)
		// {
		// 	switch (WStation.WorkstationType)
		// 	{
		// 		case Workstation.Type.Burger:
		// 			BurgerCount
		// 			break;

		// 	}
		// }

		//WIP
		int BurgersDone = WorkStations.Sum(Station => Station.TimesCompleted);
		UserInterface.Instance.Hud.BurgerCount = BurgersDone;

	}
	
}
