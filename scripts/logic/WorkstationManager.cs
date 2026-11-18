using System;
using System.Collections.Generic;
using System.Linq;
using game.ui.user_interface;
using Godot;

public partial class WorkstationManager : CharacterManager
{
	public List<Spawn> Spawns { get; private set; }
	public List<Workstation> Stations { get; private set; }
	private PackedScene playableScene = GD.Load<PackedScene>("res://scripts/npc/playable.tscn");

	public override void _Ready()
	{
		// register
		Spawns = Global.FindAllOfType<Spawn>(this);
		Stations = Global.FindAllOfType<Workstation>(this);
	}

	public override void _Process(double delta)
	{
		//WIP
		int BurgersDone = Stations.Where(Station => Station.WorkstationType == Workstation.Type.Burger).Sum(Station => Station.TimesCompleted);
		UserInterface.Instance.Hud.BurgerCount = BurgersDone;
	}

	public void SpawnEmployee()
	{
		Playable character = playableScene.Instantiate<Playable>();
		character.CharacterType = Playable.Type.Employee;
		character.GlobalPosition = Spawns[GD.RandRange(0, Spawns.Count - 1)].GlobalPosition;

		Workstation station = Stations.Where(s => s.currentWorkers.Count < s.MaxWorkers).OrderBy(s => s.currentWorkers.Count).FirstOrDefault();
		station?.AddToStation(character);
		// register
		AddChild(character);
		Characters.Add(character);
	}
}
