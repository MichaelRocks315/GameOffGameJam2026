using System;
using System.Collections.Generic;
using System.Linq;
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


	public override void _Ready()
	{
		// register
		Spawns = Global.FindAllOfType<Spawn>(this);
		Exits = Global.FindAllOfType<Exit>(this);
		Stations = Global.FindAllOfType<CustomerStation>(this);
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

		// register
		AddChild(character);
		Characters.Add(character);
	}

	public Vector2 GetRandomExitGP() => Exits[GD.RandRange(0, Exits.Count - 1)].GlobalPosition;

	public void DespawnCustomer(Playable character)
	{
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
}
