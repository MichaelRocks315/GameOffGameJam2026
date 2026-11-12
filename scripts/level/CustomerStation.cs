using System;
using System.Collections.Generic;
using Godot;

public partial class CustomerStation : StaticBody2D
{
	[ExportGroup("Customers")]
	[Export]
	public virtual int MaxCustomers { get; private set; } = 1;

	public Vector2I GridCoordinate { get; private set; }
	public readonly List<Playable> currentCustomers = [];

	// nodes
	public Sprite2D DebugSprite { get; private set; }
	public CustomerstationArea CSArea { get; private set; }
	public Node2D Pathfinder { get; private set; }
	public CustomerAI Ai { get; private set; }


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AddToGroup(Global.NodeGroup.CustomerStation.ToString());

		DebugSprite = GetNode<Sprite2D>("%DebugSprite");
		DebugSprite.Visible = false;
		CSArea = GetNode<CustomerstationArea>("%CustomerstationArea");
		Pathfinder = GetNode<Node2D>("%Pathfinder");
		Ai = GetNode<CustomerAI>("%CustomerAI");

		// figure out how to get this stuff better
		GridCoordinate = Global.Instance.Main.PlayableLayer.TileAt(Pathfinder.GlobalPosition);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void AddCustomer(Playable character)
	{
		if (currentCustomers.Count < MaxCustomers)
		{
			currentCustomers.Add(character);
		}
	}

	public void RemoveCustomer()
	{

	}
}