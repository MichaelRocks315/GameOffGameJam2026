using System;
using System.Collections.Generic;
using System.Linq;
using game.scripts.logic;
using Godot;

public partial class Playable : CharacterBody2D
{
	public enum Type
	{
		Employee,
		Enemy,
		Customer
	}
	// data (could convert back Arch ECS)
	[ExportGroup("Movement")]
	[Export]
	public float Speed { get; private set; } = 100f;
	[Export]
	public float Acceleration { get; private set; } = 1000f;
	[ExportGroup("Character")]
	[Export]
	public Type CharacterType { get; set; } = Type.Employee;
	[Export]
	public bool Possessable { get; set; } = true;
	[Export]
	public bool Workable { get; set; } = true;
	[ExportGroup("Stats")]
	[Export]
	public int MaxHealth { get; private set; } = 100;
	[Export]
	public int Health { get; private set; } = 100;
	[ExportGroup("Enemy")]
	[Export]
	public double RepathInterval { get; private set; } = 0.3;

	// internal data
	public bool UpdateVisuals { get; set; } = true;
	public bool IsPossessed { get; set; } = false;
	private double repathTimer = 0;


	// objects
	public Workstation Workstation { get; set; }
	public CustomerStation CustomerStation { get; set; }
	public Queue<Vector2I> NavigationPath { get; set; } = [];
	public StateMachine<JobState> JobStateMachine { get; set; }
	public StateMachine<CustomerState> CustomerStateMachine { get; set; }
	public bool OrderServed { get; set; }

	// nodes
	public AnimatedSprite2D Sprite;
	public CollisionShape2D CollisionHitbox { get; private set; }
	public PossessionArea PossessionArea { get; private set; }
	public Area2D WorkArea { get; private set; }
	public IndicatorManager IndicatorManager { get; private set; }
	public Area2D Hitbox { get; private set; }


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();
		AddToGroup(Global.NodeGroup.Playable.ToString());

		Sprite = GetNode<AnimatedSprite2D>("%AnimatedSprite2D");
		CollisionHitbox = GetNode<CollisionShape2D>("%CollisionHitbox");
		IndicatorManager = GetNode<IndicatorManager>("%IndicatorManager");
		IndicatorManager.Reset();
		PossessionArea = GetNode<PossessionArea>("%PossessionArea");
		PossessionArea.AreaEntered += OnAreaEntered;
		PossessionArea.AreaExited += OnAreaExited;
		WorkArea = GetNode<Area2D>("%WorkArea");
		Hitbox = GetNode<Area2D>("%Hitbox");

		// type specific code goes here
		switch (CharacterType)
		{
			case Type.Employee:
				Workable = true;
				Possessable = true;
				MaxHealth = 20;
				break;
			case Type.Enemy:
				Workable = false;
				Possessable = false;
				Speed = 50;
				MaxHealth = 10;
				break;
			case Type.Customer:
				Workable = false;
				Possessable = false;
				MaxHealth = 10;
				break;
		}
		Health = MaxHealth;
	}


	public override void _PhysicsProcess(double delta)
	{
		if (CharacterType is Type.Employee or Type.Customer)
		{
			if (!IsPossessed)
			{
				JobStateMachine?.Update(delta);
				CustomerStateMachine?.Update(delta);
				FollowPath(delta);
			}
		}
		else if (CharacterType is Type.Enemy)
		{
			UpdateEnemy(delta);
		}

		// visuals
		if (UpdateVisuals)
		{
			if (Velocity.X > 0.5 || Velocity.X < -0.5 || Velocity.Y > 0.5 || Velocity.Y < -0.5)
			{
				Sprite.Animation = "walk";
				Sprite.Play();
			}
			else
			{
				Sprite.Animation = "idle";
				Sprite.Play();
			}
			Global.UpdateSpriteOnVelocity(Sprite, this.Velocity, Speed);
		}
	}

	private void FollowPath(double delta, Vector2? directTarget = null)
	{
		PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
		Vector2 desired = Vector2.Zero;

		if (directTarget is Vector2 target)
		{
			Vector2 movingTo = target - GlobalPosition;
			// move until within range
			desired = movingTo.Length() > 1 ? movingTo.Normalized() * Speed : Vector2.Zero;
		}
		else
		{
			while (NavigationPath.TryPeek(out Vector2I cell))
			{
				Vector2 to = CellToGlobal(cell) - GlobalPosition;
				// in pixels (leave like this as opposed to / 60 so it doesn't glitch out)
				if (to.Length() <= Speed * (float)delta)
				{
					NavigationPath.Dequeue();
				}
				else
				{
					desired = to.Normalized() * Speed;
				}
				break;
			}
		}

		Velocity = Velocity.MoveToward(desired, Acceleration * (float)delta);
		MoveAndSlide();
	}

	private static Vector2 CellToGlobal(Vector2I cell)
	{
		PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
		return playableLayer.ToGlobal(playableLayer.MapToLocal(cell));
	}

	private void UpdateEnemy(double delta)
	{
		repathTimer += delta;

		PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
		Player player = Global.Instance.Player;

		// if can see player, directly go after them
		if (LOS(player.GlobalPosition))
		{
			NavigationPath.Clear();
			FollowPath(delta, player.GlobalPosition);
			return;
		}

		// recalculate:
		// - every RepathInterval
		// - if the player moves
		// - out of nav
		if (repathTimer >= RepathInterval || player.CurrentGridPosition != player.PreviousGridPosition || NavigationPath.Count == 0)
		{
			repathTimer = 0;
			NavigationPath = playableLayer.FindPath(playableLayer.TileAt(GlobalPosition), player.CurrentGridPosition);

			// throw away first one
			if (NavigationPath.Count > 1)
			{
				NavigationPath.Dequeue();
			}
		}

		FollowPath(delta);
	}

	private bool LOS(Vector2 position)
	{
		var query = new PhysicsShapeQueryParameters2D
		{
			Shape = CollisionHitbox.Shape,
			Transform = CollisionHitbox.GlobalTransform,
			// toward the position
			Motion = position - GlobalPosition,
			CollisionMask = 1,
			// ignore self hitbox
			Exclude = [GetRid()],
		};
		// result is % traveled before hitting something
		// enemy ------- wall ------ player
		//       0    0.50          1
		// result would be [0.49, 0.50], can go 49% and hits the wall at 50%
		float[] result = GetWorld2D().DirectSpaceState.CastMotion(query);
		// only true if can go 100% of the way
		return result[0] >= 1;
	}

	private void OnAreaEntered(Area2D area)
	{
		if (!Workable) return;

		if (area is WorkstationArea a && a.Owner is Workstation workstation)
		{
			workstation.AddToCandidates(this);
		}
	}

	private void OnAreaExited(Area2D area)
	{
		if (!Workable) return;

		if (area is WorkstationArea a && a.Owner is Workstation workstation)
		{
			workstation.RemoveFromCandidates(this);
		}
	}

	public void PathfindWorkstation()
	{
		if (Workstation is null) return;

		PlayableLayer layer = Global.Instance.Main.PlayableLayer;
		Vector2I from = layer.TileAt(GlobalPosition);
		Vector2I to = Workstation.GridCoordinate;

		NavigationPath = new Queue<Vector2I>(layer.FindPath(from, to));

		// GD.Print($"{Name}: {from} -> {to} | Path ({NavigationPath.Count}): {string.Join(" -> ", NavigationPath)}");
	}

	public void PathfindCustomerStation()
	{
		if (CustomerStation is null) return;

		PlayableLayer layer = Global.Instance.Main.PlayableLayer;
		Vector2I from = layer.TileAt(GlobalPosition);
		Vector2I to = CustomerStation.GridCoordinate;

		NavigationPath = new Queue<Vector2I>(layer.FindPath(from, to));

		// GD.Print($"{Name}: {from} -> {to} | Path ({NavigationPath.Count}): {string.Join(" -> ", NavigationPath)}");
	}

	public void GetCustomerAI(CustomerAI ai)
	{
		CustomerStateMachine = ai.Init(this);
	}

	public void QuitCustomerAI()
	{
		CustomerStateMachine = null;
		NavigationPath.Clear();
	}

	public void PossessMe()
	{
		// logic
		IsPossessed = true;
		JobStateMachine?.Reset();

		// visuals
		IndicatorManager.MakeVisible(IndicatorManager.PossessionIndicator);
	}

	public void UnPossessMe()
	{
		// logic
		IsPossessed = false;
		JobStateMachine?.Reset();
		// calculate path when dropped
		PathfindWorkstation();

		// possibly prevent work progress until they return into station hitbox

		// visuals
		IndicatorManager.Reset();
	}

	public void Heal(int amount)
	{
		Health += amount;
		if (Health > MaxHealth)
		{
			Health = MaxHealth;
		}
	}

	public void Damage(int amount)
	{
		Health -= amount;
		if (Health <= 0)
		{
			Die();
		}
	}

	public void Die()
	{
		// visuals

		// logic
		if (IsQueuedForDeletion()) return;
		QueueFree();
	}
}
