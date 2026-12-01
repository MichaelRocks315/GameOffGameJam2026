using System;
using System.Collections.Generic;
using System.Linq;
using game.scripts.logic;
using game.ui.user_interface;
using Godot;

public partial class Playable : CharacterBody2D
{
	public enum Type
	{
		Employee,
		Enemy,
		Customer
	}
	public enum OrderType
	{
		Burger,
		Fries,
		BurgerAndFries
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
	[Export]
	public bool Scareable { get; set; } = true;
	[ExportGroup("Stats")]
	[Export]
	public int MaxHealth { get; private set; } = 100;
	[Export]
	public int Health { get; private set; } = 100;
	[ExportGroup("Enemy")]
	[Export]
	public double RepathInterval { get; private set; } = 0.3;
	[Export]
	public float DetectionRange { get; private set; } = 200;
	[Export]
	public float ScareRange { get; private set; } = 75;

	public float WorkRate { get; private set; } = 5.00f;

	public Timer HoursWorked;

	private const int MaxHours = 2400;
	private const int MinHours = 120;

	// internal data
	public Vector2I PreviousGridPosition { get; private set; } = Vector2I.Zero;
	public Vector2I CurrentGridPosition { get; private set; } = Vector2I.Zero;
	public String CurrentAnimation { get; private set; }
	public bool IsPossessed { get; set; } = false;
	public Playable Target { get; set; }
	public Playable ScaredBy { get; set; }
	public bool Scared => ScaredBy is not null;
	private double repathTimer = 0;
	private bool movedThisFrame = false;
	public bool IsSeated { get; set; } = false;

	// objects
	public Workstation Workstation { get; set; }
	public CustomerStation CustomerStation { get; set; }
	public Queue<Vector2I> NavigationPath { get; set; } = [];
	public StateMachine<EmployeeState> JobStateMachine { get; set; }
	public StateMachine<CustomerState> CustomerStateMachine { get; set; }
	public EnemyAI.EnemyStateMachine EnemyStateMachine { get; set; }

	public bool OrderServed { get; set; }
	public OrderType orderType { get; set; } = OrderType.Burger;
	public bool Despawn { get; set; } = false;
	public bool ReadyToDie { get; set; } = false;
	public int Happiness = 3;

	// nodes
	public AnimatedSprite2D Sprite;
	private SpriteFrames KoboldFrames = GD.Load<SpriteFrames>("res://resources/kobold_sprite_frames.tres");
	public CollisionShape2D CollisionHitbox { get; private set; }
	public PossessionArea PossessionArea { get; private set; }
	public Area2D WorkArea { get; private set; }
	public IndicatorManager IndicatorManager { get; private set; }
	public Area2D Hitbox { get; private set; }

	private PackedScene EmployeeTimecard = GD.Load<PackedScene>("res://scenes/employee_timecard.tscn");
	public EmployeeTimecard Timecard { get; private set; }
	// visuals
	private ShaderMaterial damageMat;
	private Tween damageTween;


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
		damageMat = (Godot.ShaderMaterial)Sprite.Material;

		// type specific code goes here
		switch (CharacterType)
		{
			case Type.Employee:
				Workable = true;
				Possessable = true;
				MaxHealth = 20;
				AddToGroup(Global.NodeGroup.FreeEmployee.ToString());

				HoursWorked = new Timer();
				HoursWorked.WaitTime = GD.RandRange(30, 80);
				HoursWorked.OneShot = true;
				HoursWorked.Autostart = true;
				AddChild(HoursWorked);

				Timecard = EmployeeTimecard.Instantiate<EmployeeTimecard>();
				Timecard.Init(this);
				UserInterface.Instance.Hud.GetNode<Control>("%EmployeeShifts").AddChild(Timecard);

				break;
			case Type.Enemy:
				Workable = false;
				Possessable = false;
				Scareable = false;
				Speed = 50;
				MaxHealth = 3;
				break;
			case Type.Customer:
				Sprite.SpriteFrames = KoboldFrames;
				Workable = false;
				Possessable = false;
				MaxHealth = 10;
				AddToGroup(Global.NodeGroup.Customer.ToString());
				break;
		}
		Health = MaxHealth;
	}

	public override void _PhysicsProcess(double delta)
	{
		PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
		PreviousGridPosition = CurrentGridPosition;
		CurrentGridPosition = playableLayer.TileAt(GlobalPosition);

		movedThisFrame = false;
		if (CharacterType is Type.Employee or Type.Customer)
		{
			if (!IsPossessed && !Despawn)
			{
				JobStateMachine?.Update(delta);
				CustomerStateMachine?.Update(delta);
			}
		}
		else if (CharacterType is Type.Enemy)
		{
			EnemyStateMachine?.Update(delta);
		}

		// if no movement slow to a stop
		if (!movedThisFrame && !IsPossessed && !Despawn)
		{
			Velocity = Velocity.MoveToward(Vector2.Zero, Acceleration * (float)delta);
			MoveAndSlide();
		}

		// let work finish
		if (!Despawn && CharacterType is Type.Employee &&
			(JobStateMachine is null || (JobStateMachine.Current is EmployeeAI.GoToWorkstation && HoursWorked.IsStopped())))
		{
			ShiftEnd();
		}

		// visuals
		IndicatorManager.MakeVisible(GetIndicator());
		UpdateAnimation(GetAnimation());
		if (!(CharacterType is Type.Customer && IsSeated)) UpdateFacing();


		// walking out of store and despawning
		if (Despawn)
		{
			bool despawnme = false;
			Vector2I ExitTile = playableLayer.TileAt(Global.Instance.Main.WorkstationManager.Exits[0].GlobalPosition);
			if (NavigationPath.Count == 0)
			{
				NavigationPath = playableLayer.FindPath(CurrentGridPosition, ExitTile);
				if (NavigationPath.Count == 0)
				{
					despawnme = true;
				}
			}

			FollowPath(delta);

			if (CurrentGridPosition == ExitTile)
			{
				despawnme = true;
			}

			if (despawnme)
			{
				if (IsQueuedForDeletion()) return;
				QueueFree();
			}
		}
	}

	public void ShiftEnd()
	{
		if (Despawn) return;

		if (IsInstanceValid(Timecard) && !Timecard.IsQueuedForDeletion())
		{
			Timecard.ClockOut();
		}
		Global.Instance.Main.WorkstationManager.DespawnEmployee(this);
	}

	private Sprite2D GetIndicator()
	{
		if (IsPossessed) return IndicatorManager.PossessionIndicator;
		if (Scared) return IndicatorManager.ScaredIndicator;

		object state = (object)CustomerStateMachine?.Current
			?? (object)JobStateMachine?.Current
			?? EnemyStateMachine?.Current;

		Sprite2D orderIndicator = IndicatorManager.BurgerIndicator;
		switch (orderType)
		{
			case OrderType.Fries:
				orderIndicator = IndicatorManager.FriesIndicator;
				break;

			case OrderType.BurgerAndFries:
				orderIndicator = IndicatorManager.BFIndicator;
				break;
		}

		return state switch
		{
			CustomerAI.OrderAtStation => IndicatorManager.QuestionIndicator,
			CustomerAI.EatingFood => IndicatorManager.EatingIndicator,
			CustomerAI.WaitForOrder => orderIndicator,
			EnemyAI.LookForTarget => IndicatorManager.QuestionIndicator,
			EnemyAI.TrackTarget => IndicatorManager.ScaringIndicator,
			_ => null,
		};
	}

	private string GetAnimation()
	{
		bool moving = Velocity.LengthSquared() > 0.25f;

		if (IsPossessed) return moving ? "walk" : "idle";
		if (Scared) return "idle";

		object state = (object)CustomerStateMachine?.Current
			?? (object)JobStateMachine?.Current
			?? EnemyStateMachine?.Current;

		string anim = state switch
		{
			CustomerAI.OrderAtStation => "sit",
			CustomerAI.WaitForOrder => "sit",
			CustomerAI.EatingFood => "sit",
			// EnemyAI. => "",
			// Job.AtTable => "idle",
			_ => null,
		};

		return anim ?? (moving ? "walk" : "idle");
	}

	public void UpdateFacing()
	{
		if (IsPossessed)
		{
			Vector2 aim = Global.Instance.Player.GetAim();

			if (aim.X <= 0)
			{
				Sprite.FlipH = true;
			}
			else
			{
				Sprite.FlipH = false;
			}
		}
		else
		{
			// don't swap within 5% of speed
			float swap = Speed * 0.05f;
			if (Velocity.X < -swap)
			{
				Sprite.FlipH = true;
			}
			else if (Velocity.X > swap)
			{
				Sprite.FlipH = false;
			}
		}
	}

	public void FollowPath(double delta, Vector2? directTarget = null)
	{
		movedThisFrame = true;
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
					continue;
				}

				desired = to.Normalized() * Speed;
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

	public bool LOS(Vector2 position)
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

	public void UpdateJob(Resource icon)
	{
		GetNode<Sprite2D>("%JobIcon").Show();
		GetNode<Sprite2D>("%JobIcon").Texture = icon as Texture2D;
		if (IsInstanceValid(Timecard)) Timecard.UpdateJobIcon(icon);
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

		if (JobStateMachine?.Current is EmployeeAI.ServeCustomer serving && IsInstanceValid(serving.context.Customer))
		{
			Global.Instance.Main.CustomerManager.Orders.Enqueue(serving.context.Customer);
		}
		JobStateMachine?.Reset();

		NavigationPath.Clear();

		//visuals
		GetNode<Sprite2D>("%JobIcon").Show();
	}

	public void UnPossessMe()
	{
		// logic
		IsPossessed = false;
		JobStateMachine?.Reset();
		// calculate path when dropped
		PathfindWorkstation();

		//visuals
		GetNode<Sprite2D>("%JobIcon").Hide();

		// possibly prevent work progress until they return into station hitbox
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
		FlashDamage();
		if (Health <= 0)
		{
			Die();
		}
	}

	public void Die()
	{
		// visuals
		CpuParticles2D poof = new()
		{
			OneShot = true,
			Explosiveness = 1f,
			Amount = 16,
			Lifetime = 0.5,
			Spread = 180f,
			Gravity = Vector2.Zero,
			InitialVelocityMin = 40f,
			InitialVelocityMax = 90f,
			DampingMin = 120f,
			DampingMax = 160f,
			ScaleAmountMin = 3f,
			ScaleAmountMax = 6f,
			ColorRamp = new Gradient { Colors = [Colors.White, new Color(1, 1, 1, 0)] },
			GlobalPosition = GlobalPosition,
			Emitting = true
		};
		poof.Finished += poof.QueueFree;

		// add to parent or else it will just die with the below QueueFree
		GetParent().AddChild(poof);

		// logic
		if (CharacterType is Type.Enemy)
		{
			Global.Instance.Main.EnemyManager.Characters.Remove(this);
		}
		if (IsQueuedForDeletion()) return;
		QueueFree();
	}

	public override void _ExitTree()
	{
		Unscare();
	}


	public void UpdateAnimation(string anim)
	{
		if (anim == CurrentAnimation) return;

		CurrentAnimation = anim;
		Sprite.Play(anim);
	}

	public void Scare()
	{
		if (Target is null || Target.Scared) return;

		// logic
		if (Target.JobStateMachine is not null) Target.JobStateMachine.Paused = true;
		if (Target.CustomerStateMachine is not null) Target.CustomerStateMachine.Paused = true;
		Target.ScaredBy = this;
		Target.Velocity = Vector2.Zero;

		// visuals
		if (!Target.IsPossessed)
		{
			Target.IndicatorManager.MakeVisible(Target.IndicatorManager.ScaredIndicator);
			Target.UpdateAnimation("idle");
		}
	}

	public void Unscare()
	{
		if (Target is null || Target.ScaredBy != this) return;

		// logic
		if (Target.JobStateMachine is not null) Target.JobStateMachine.Paused = false;
		if (Target.CustomerStateMachine is not null) Target.CustomerStateMachine.Paused = false;
		Target.ScaredBy = null;

		Target.IndicatorManager.Reset();
	}

	private void FlashDamage(double duration = 0.25)
	{
		damageTween?.Kill();

		damageMat.SetShaderParameter("amount", 1.0f);
		damageTween = CreateTween();
		damageTween.TweenProperty(damageMat, "shader_parameter/amount", 0.0f, duration);
	}
}
