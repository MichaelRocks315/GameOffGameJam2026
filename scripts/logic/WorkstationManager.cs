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
	public List<Exit> Exits { get; private set; }
	private PackedScene playableScene = GD.Load<PackedScene>("res://scripts/npc/playable.tscn");


	private const int STARTINGEMPLOYEECOUNT = 2;
	private const int MAXEMPLOYEECOUNT = 7;
	private const int MINEMPLOYEECOUNT = 2;
	private Timer ShiftTimer;

	public int Likes { get; set; } = 0;
	public int Dislikes { get; set; } = 0;
	public int ScoreToWin { get; set; } = 5;
	public int MaxDishes { get; set; } = 10;
	public int Dishes { get; set; } = 10;
	public int Inventory { get; set; } = 20;
	public int MaxBurgers { get; set; } = 10;
	public int Burgers { get; set; } = 0;
	public int MaxFries { get; set; } = 5;
	public int Fries { get; set; } = 0;
	public int MaxOrders { get; set; } = 16;
	public int Orders { get; set; } = 0;
	public int Potatoes { get; set; } = 0;
	public int Beef { get; set; } = 0;
	public int Trash { get; set; } = 0;


	private Dictionary<Workstation.Type, List<Workstation>> WorkstationsByType = new();
	public override void _Ready()
	{
		UserInterface.Instance.Hud.Show();

		// register
		Spawns = Global.FindAllOfType<Spawn>(this);
		Stations = Global.FindAllOfType<Workstation>(this);
		Exits = Global.FindAllOfType<Exit>(this);

		ShiftTimer = new Timer();
		ShiftTimer.WaitTime = 25;
		ShiftTimer.Autostart = true;
		ShiftTimer.Timeout += ManageShifts;
		AddChild(ShiftTimer);
		ShiftTimer.Start();

		foreach (Workstation.Type type in Enum.GetValues<Workstation.Type>())
		{
			WorkstationsByType[type] = new List<Workstation>();
		}

		foreach (Workstation W in Stations)
		{
			WorkstationsByType[W.WorkstationType].Add(W);
		}

		for (int i = 0; i < STARTINGEMPLOYEECOUNT; i++)
		{
			SpawnEmployee();
		}
	}

	public override void _Process(double delta)
	{
	}

	public void IncrementWorkstationScore(Workstation Station)
	{
		switch (Station.WorkstationType)
		{
			case Workstation.Type.Burger:
				Burgers++;
				Dishes--;
				Beef--;
				//Inventory--;
				break;

			case Workstation.Type.Fries:
				Fries++;
				Potatoes--;
				//Inventory--;
				break;

			case Workstation.Type.Dishes:
				Dishes++;
				if (Dishes < MaxDishes)
				{
					Station.ResourceVisual.Show();
				}
				break;

			case Workstation.Type.FoodPrep:
				Potatoes++;
				Beef++;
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
		AddChild(character);

		Workstation station = Stations.Where(s => s.currentWorkers.Count < s.MaxWorkers).OrderBy(s => s.currentWorkers.Count).FirstOrDefault();
		station?.AddToStation(character);

		// register
		Characters.Add(character);
	}

	public void DespawnEmployee(Playable character)
	{
		character.Workstation?.RemoveFromStation(character);
		Characters.Remove(character);

		if (character.IsPossessed)
		{
			Global.Instance.Player.UnPossess();
		}

		if (character.JobStateMachine?.Current is EmployeeAI.ServeCustomer)
		{
			Global.Instance.Main.CustomerManager.Orders.Enqueue(((EmployeeAI.ServeCustomer)character.JobStateMachine.Current).context.Customer);
		}

		character.Despawn = true;
		character.Workable = false;
		character.Possessable = false;
		if (Global.Instance.Player.possesionCandidates.Contains(character))
		{
			Global.Instance.Player.possesionCandidates.Remove(character);
		}
		PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
		Vector2I ExitTile = playableLayer.TileAt(Global.Instance.Main.WorkstationManager.GetRandomExitGP());
		character.NavigationPath = playableLayer.FindPath(character.CurrentGridPosition, ExitTile);

		int EmployeeCount = GetTree().GetNodesInGroup(Global.NodeGroup.WorkingEmployee.ToString()).Count +
		GetTree().GetNodesInGroup(Global.NodeGroup.FreeEmployee.ToString()).Count;

		//Increase chance to spawn employee when one leaves. Also gurantees employeecount will not go past the minimum
		ManageShifts();
	}


	public void ManageShifts()
	{
		int EmployeeCount = GetTree().GetNodesInGroup(Global.NodeGroup.WorkingEmployee.ToString()).Count +
		GetTree().GetNodesInGroup(Global.NodeGroup.FreeEmployee.ToString()).Count;

		if (EmployeeCount >= MAXEMPLOYEECOUNT) { return; }
		else if (EmployeeCount <= MINEMPLOYEECOUNT)
		{
			SpawnEmployee();
			return;
		}

		float SpawnChance = 1f - ((float)EmployeeCount / MAXEMPLOYEECOUNT);
		if (GD.Randf() <= SpawnChance)
		{
			SpawnEmployee();
		}

	}

	public Vector2 GetRandomExitGP() => Exits[GD.RandRange(0, Exits.Count - 1)].GlobalPosition;

	public void WinLoseCondition()
	{
		bool playerWon = Likes >= ScoreToWin;
		if (!playerWon && Dislikes < ScoreToWin)
		{
			return;
		}

		var packedScene = GD.Load<PackedScene>("res://scenes/win_screen.tscn");
		var newScene = packedScene.Instantiate<WinScreen>();

		GetTree().Root.AddChild(newScene);

		GetTree().CurrentScene.QueueFree();
		GetTree().CurrentScene = newScene;

		newScene.Init(playerWon);
	}
}
