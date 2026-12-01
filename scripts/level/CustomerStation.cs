using System;
using System.Collections.Generic;
using Godot;

public partial class CustomerStation : StaticBody2D
{
	public Vector2I GridCoordinate { get; private set; }
	public readonly List<Playable> currentCustomers = [];

	// nodes
	public Sprite2D DebugSprite { get; private set; }
	public CustomerstationArea CSArea { get; private set; }
	public Sprite2D Pathfinder { get; private set; }
	public CustomerAI Ai { get; private set; }
	public SeatsManager SeatsManager { get; private set; }


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AddToGroup(Global.NodeGroup.CustomerStation.ToString());

		DebugSprite = GetNode<Sprite2D>("%DebugSprite");
		DebugSprite.Visible = false;
		CSArea = GetNode<CustomerstationArea>("%CustomerstationArea");
		Pathfinder = GetNode<Sprite2D>("%Pathfinder");
		Pathfinder.Visible = false;
		Ai = GetNode<CustomerAI>("%CustomerAI");
		SeatsManager = GetNode<SeatsManager>("%SeatsManager");

		// figure out how to get this stuff better
		GridCoordinate = Global.Instance.Main.PlayableLayer.TileAt(Pathfinder.GlobalPosition);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void AddCustomer(Playable character)
	{
		if (!IsFull())
		{
			character.CustomerStation?.RemoveCustomer(character);

			currentCustomers.Add(character);

			character.CustomerStation = this;
			character.GetCustomerAI(Ai);
		}
	}

	public void RemoveCustomer(Playable character)
	{
		currentCustomers.Remove(character);
		SeatsManager.RemoveFromSeat(character);
		if (character.CustomerStation == this) character.CustomerStation = null;
		character.QuitCustomerAI();
	}

	public bool IsEmpty() => currentCustomers.Count == 0;
	public bool IsFull() => currentCustomers.Count >= SeatsManager.Seats.Count;
}
