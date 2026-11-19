using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using game.ui.user_interface;
using Godot;

public partial class WorkstationManager : CharacterManager
{
	public List<Spawn> Spawns { get; private set; }
	public List<Workstation> Stations { get; private set; }
	private PackedScene playableScene = GD.Load<PackedScene>("res://scripts/npc/playable.tscn");

	private Dictionary<Workstation.Type, List<Workstation>>WorkstationsByType = new();
	public override void _Ready()
	{
		// register
		Spawns = Global.FindAllOfType<Spawn>(this);
		Stations = Global.FindAllOfType<Workstation>(this);


		foreach (Workstation.Type type in Enum.GetValues<Workstation.Type>())
		{
			WorkstationsByType[type] = new List<Workstation>();
		}

		foreach (Workstation W in Stations)
		{
			WorkstationsByType[W.WorkstationType].Add(W);
		}
	}

	public override void _Process(double delta)
	{
		
	}

	public void IncrementWorkstationScore(Workstation Station)
	{
		switch(Station.WorkstationType)
				{
					case Workstation.Type.Burger:

						if (UserInterface.Instance.Hud.InventoryCount > 0)
						{
							UserInterface.Instance.Hud.BurgerCount ++;
							UserInterface.Instance.Hud.InventoryCount--;
						}
						else
						{
							GD.Print("No room for Burger");
						}
						break;

					case Workstation.Type.Fries:
						UserInterface.Instance.Hud.FriesCount ++;
						UserInterface.Instance.Hud.InventoryCount--;
						break;

					default:
						return;
				}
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
