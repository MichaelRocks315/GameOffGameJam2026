using System;
using System.Collections.Generic;
using System.Linq;
using game.ui.user_interface;
using Godot;

public partial class WorkstationManger : Node
{
	public List<Workstation> WorkStations { get; private set; }


	private PackedScene workstation = GD.Load<PackedScene>("res://scenes/workstation.tscn");

	public override void _Ready()
	{
		// register
		WorkStations = Global.FindAllOfType<Workstation>(this);
	}

	public override void _PhysicsProcess(double delta)
	{
		
	}
}
