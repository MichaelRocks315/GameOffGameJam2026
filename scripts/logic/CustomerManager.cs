using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Godot;

public partial class CustomerManager : CharacterManager
{
	public List<Spawn> Spawns { get; private set; }
	public List<Exit> Exits { get; private set; }
	public List<CustomerStation> Stations { get; private set; }
	public Queue<Playable> Orders { get; private set; } = [];
	public Queue<Trash> Trash { get; private set; } = [];

	private readonly PackedScene playableScene = GD.Load<PackedScene>("res://scripts/npc/playable.tscn");
	private readonly PackedScene trashScene = GD.Load<PackedScene>("res://scenes/trash.tscn");

	//TODO this should dynamically be based on how many seats in the restaurant there are
	private const int MAXCUSTOMERCOUNT = 16;
	private Timer CustomerTimer;

	public override void _Ready()
	{
		// register
		Spawns = Global.FindAllOfType<Spawn>(this);
		Exits = Global.FindAllOfType<Exit>(this);
		Stations = Global.FindAllOfType<CustomerStation>(this);

		CustomerTimer = new Timer();
		CustomerTimer.WaitTime = 15; //this is initial wait time
		CustomerTimer.Autostart = false;
		CustomerTimer.Timeout += () => _ = ManageCustomers();
		AddChild(CustomerTimer);
		CustomerTimer.Start();
	}

	public override void _PhysicsProcess(double delta)
	{
		// assign waiting customers to an open station
		var openStations = Stations.Where(s => !s.IsFull()).ToList();
		foreach (Playable character in Characters)
		{
			if (openStations.Count == 0) break;

			if (character.CustomerStation is null)
			{
				CustomerStation station = openStations[GD.RandRange(0, openStations.Count - 1)];
				station.AddCustomer(character);

				if (station.IsFull()) openStations.Remove(station);
			}
		}
		//Update variable for HUD
		Global.Instance.Main.WorkstationManager.Orders = Orders.Count;
		Global.Instance.Main.WorkstationManager.Trash = Trash.Count;
		// TODO: affects score somehow
	}

	public void SpawnCustomer()
	{
		Playable character = playableScene.Instantiate<Playable>();
		character.CharacterType = Playable.Type.Customer;
		character.GlobalPosition = Spawns[GD.RandRange(0, Spawns.Count - 1)].GlobalPosition;

		// 1 in 5 customers spawns an enemy
		if (GD.RandRange(1, 5) == 1)
		{
			Global.Instance.Main.EnemyManager.SpawnEnemy();
		}

		// register
		AddChild(character);
		Characters.Add(character);
	}

	public Vector2 GetRandomExitGP() => Exits[GD.RandRange(0, Exits.Count - 1)].GlobalPosition;

	public void DespawnCustomer(Playable character)
	{
		character.CustomerStation?.RemoveCustomer(character);
		character.CustomerStation = null;
		Characters.Remove(character);
		if (character.IsQueuedForDeletion()) return;
		character.QueueFree();
	}

	public void SpawnTrash(Vector2I coordinate)
	{
		PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
		Trash trash = trashScene.Instantiate<Trash>();
		trash.ZIndex = -1;
		trash.GlobalPosition = playableLayer.PositionAt(coordinate);
		trash.FlipH = GD.Randf() >= 0.5f;

		// register
		AddChild(trash);
		Trash.Enqueue(trash);
	}

	public void LeaveReview(Playable character)
	{
		WorkstationManager workstationManager = Global.Instance.Main.WorkstationManager;
		int ScaredCount = 0;

		GetNode<PopupText>("/root/PopupText").DisplayPopup("Slow Service", Global.Instance.Player.GetNode<Node2D>("%PopupTextOrigin").GlobalPosition, false);

		//1 in every 3 customers should leave a review
		if (GD.RandRange(1, 3) != 1)
		{
			//not leaving review
			return;
		}
		//Happiness is effected by trash count, scared customer count, and order time
		//also if the reviewing customer is scared, if thats possible

		//order timer in CustomerAI already decrements for that factor

		//this is a jank solution to know if the timer ranout for this customer
		if (character.Happiness < 3)
		{
			GetNode<PopupText>("/root/PopupText").DisplayPopup("Slow Service", Global.Instance.Player.GetNode<Node2D>("%PopupTextOrigin").GlobalPosition, false);
		}

		if (workstationManager.Trash > 2)
		{
			character.Happiness--;
			GetNode<PopupText>("/root/PopupText").DisplayPopup("Lots of Trash", Global.Instance.Player.GetNode<Node2D>("%PopupTextOrigin").GlobalPosition, false);
		}

		if (character.Scared)
		{
			character.Happiness--;
		}

		foreach (Playable customer in GetTree().GetNodesInGroup(Global.NodeGroup.Customer.ToString()))
		{
			if (customer.Scared)
			{
				ScaredCount++;
			}
		}

		if (ScaredCount > 3)
		{
			character.Happiness--;
			GetNode<PopupText>("/root/PopupText").DisplayPopup("Scared Customers", Global.Instance.Player.GetNode<Node2D>("%PopupTextOrigin").GlobalPosition, false);
		}

		if (character.Happiness < 2)
		{
			workstationManager.Dislikes++;
		}
		else
		{
			workstationManager.Likes++;
		}

		workstationManager.WinLoseCondition();

	}

	public async Task ManageCustomers()
	{
		int CustomerCount = GetTree().GetNodesInGroup(Global.NodeGroup.Customer.ToString()).Count;

		if (CustomerCount >= MAXCUSTOMERCOUNT) { return; }

		float SpawnChance = 1f - ((float)CustomerCount / MAXCUSTOMERCOUNT);
		if (GD.Randf() <= SpawnChance)
		{
			int GroupSize = GD.RandRange(1, 4);
			for (int i = 0; i < GroupSize; i++)
			{
				SpawnCustomer();

				await ToSignal(
				GetTree().CreateTimer(0.3),
				SceneTreeTimer.SignalName.Timeout
			);

			}

		}

		CustomerTimer.WaitTime = GD.RandRange(15, 25);
		CustomerTimer.Start();

	}

}
