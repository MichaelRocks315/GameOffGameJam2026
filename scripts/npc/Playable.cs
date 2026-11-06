using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class Playable : CharacterBody2D
{
	[Export] public float Speed { get; private set; } = 100f;
	[Export] public float Acceleration { get; private set; } = 1000f;
	public enum Type
	{
		Zombie,
		Skeleton
	}
	public Workstation Workstation { get; set; }
	public Sprite2D sprite;
	public Control PossessionIndicator { get; private set; }
	public Queue<Vector2I> NavigationPath { get; private set; } = [];

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();

		sprite = GetNode<Sprite2D>("%Sprite");
		PossessionIndicator = GetNode<Control>("%PossessionIndicator");
		PossessionIndicator.Visible = false;
	}


	public override void _PhysicsProcess(double delta)
	{
		PlayableLayer PlayableLayer = Global.Instance.Main.PlayableLayer;
		Vector2 desired = Vector2.Zero;

		if (Workstation is not null && NavigationPath.TryPeek(out Vector2I cell))
		{
			Vector2 to = PlayableLayer.ToGlobal(PlayableLayer.MapToLocal(cell)) - GlobalPosition;

			if (to.Length() <= Speed / 60)
				NavigationPath.Dequeue();
			else
				desired = to.Normalized() * Speed;
		}

		Velocity = Velocity.MoveToward(desired, Acceleration * (float)delta);
		MoveAndSlide();
	}

	public void PathfindWorkstation()
	{
		if (Workstation is null) return;

		PlayableLayer layer = Global.Instance.Main.PlayableLayer;
		NavigationPath = new Queue<Vector2I>(layer.FindPath(from: layer.TileAt(GlobalPosition), to: Workstation.GridCoordinate));
	}
}
