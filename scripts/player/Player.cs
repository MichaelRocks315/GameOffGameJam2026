using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class Player : CharacterBody2D
{
	[Export]
	public float Speed { get; private set; } = 200f;
	[Export]
	public float Acceleration { get; private set; } = 1000f;
	[Export]
	public float Friction { get; private set; } = 2000f;

	public AnimatedSprite2D Sprite { get; private set; }
	public TileMapLayer GhostLayerCopy { get; private set; }
	public Vector2I PreviousGridPosition { get; private set; } = Vector2I.Zero;
	public Vector2I CurrentGridPosition { get; private set; } = Vector2I.Zero;

	// possession
	public Playable Possessed { get; set; }
	public PossessionArea PossessionArea { get; private set; }
	public readonly List<Playable> possesionCandidates = [];
	public bool DrawPossesionTargeting { get; set; } = false;
	public bool DrawAssignmentTargeting { get; set; } = false;


	public AttackBox AttackBox { get; private set; }
	private Vector2 attackOriginalPos;
	private float attackRadius;

	// controller support
	private float gap = 150f;
	private float deadzone = 0.2f;
	private bool usingController = false;
	private Vector2 prevAim = Vector2.Zero;

	public override void _EnterTree()
	{
		base._EnterTree();
		Global.Instance.AttachPlayer(this);
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();
		ProcessPriority = 0;

		Sprite = GetNode<AnimatedSprite2D>("%AnimatedSprite2D");
		Sprite.SelfModulate = Sprite.SelfModulate with { A = 0.75f };
		Sprite.ClipChildren = ClipChildrenMode.AndDraw;

		GhostLayerCopy = new TileMapLayer
		{
			TileSet = Global.Instance.Main.GhostLayer.TileSet,
			TileMapData = Global.Instance.Main.GhostLayer.TileMapData,
			CollisionEnabled = false,
			NavigationEnabled = false,
			OcclusionEnabled = false,
		};
		Sprite.AddChild(GhostLayerCopy);

		PossessionArea = GetNode<PossessionArea>("%PossessionArea");
		PossessionArea.AreaEntered += OnAreaEntered;
		PossessionArea.AreaExited += OnAreaExited;

		AttackBox = GetNode<AttackBox>("%AttackBox");
		attackOriginalPos = AttackBox.Position;
		if (AttackBox.Circle.Shape is CircleShape2D circle)
		{
			attackRadius = circle.Radius;
		}
	}

	public override void _Input(InputEvent @event)
	{
		switch (@event)
		{
			case InputEventMouseMotion:
			case InputEventMouseButton:
				usingController = false;
				break;
			case InputEventJoypadButton:
				usingController = true;
				break;
			case InputEventJoypadMotion motion when Mathf.Abs(motion.AxisValue) > deadzone:
				usingController = true;
				break;
		}
		// this line from my idle game to prevent memory leak
		// trigger GC (memory leak https://github.com/godotengine/godot/issues/78065)
		@event.Dispose();
	}

	public Vector2 GetAimPosition()
	{
		if (usingController)
		{
			Vector2 input_dir = Input.GetVector(
				Global.UserControls.MoveLeft.ToString(),
				Global.UserControls.MoveRight.ToString(),
				Global.UserControls.MoveUp.ToString(),
				Global.UserControls.MoveDown.ToString(),
				deadzone
			);
			if (input_dir != Vector2.Zero)
				prevAim = input_dir.Normalized();

			return GlobalPosition + prevAim * gap;
		}

		return GetGlobalMousePosition();
	}

	public Vector2 GetAim()
	{
		return GlobalPosition.DirectionTo(GetAimPosition());
	}

	public override void _PhysicsProcess(double delta)
	{
		PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
		PreviousGridPosition = CurrentGridPosition;
		CurrentGridPosition = playableLayer.TileAt(GlobalPosition);

		CleanPossessionCandidates();

		// movement
		Vector2 input_dir = Input.GetVector(
			Global.UserControls.MoveLeft.ToString(),
			 Global.UserControls.MoveRight.ToString(),
			Global.UserControls.MoveUp.ToString(),
			Global.UserControls.MoveDown.ToString()
		);

		if (input_dir != Vector2.Zero)
		{
			// logic
			this.Velocity = this.Velocity.MoveToward(input_dir * Speed, Acceleration * (float)delta);

			// visuals
			Sprite.Animation = "walk";
			Sprite.Play();
		}
		else
		{
			this.Velocity = this.Velocity.MoveToward(Vector2.Zero, Friction * (float)delta);
			Sprite.Animation = "idle";
			Sprite.Play();
		}
		this.MoveAndSlide();

		// make character aim at mouse / controller
		Vector2 mousePos = GetAim();
		Vector2 aim = mousePos.Normalized();
		if (mousePos == Vector2.Zero)
		{
			aim = Vector2.Down;
		}

		// move attack hitbox
		float attackGap = 3;
		AttackBox.Position = attackOriginalPos + aim * (attackGap + attackRadius);
		AttackBox.Rotation = aim.Angle();

		// possession 
		if (Input.IsActionJustPressed(Global.UserControls.Possess.ToString()) && playableLayer.IsPlayable(CurrentGridPosition))
		{
			if (IsPossessing())
			{
				UnPossess();
			}
			else
			{
				if (possesionCandidates.Count > 0)
				{
					var closest = possesionCandidates.MinBy(x => GlobalPosition.DistanceSquaredTo(x.GlobalPosition));

					Possess(closest);
				}
			}
		}

		if (IsPossessing())
		{
			Possessed.Position = this.Position;
			Possessed.Velocity = this.Velocity;

			if (Input.IsActionJustPressed(Global.UserControls.Attack.ToString()))
			{
				// in pixels
				int gap = 5;
				AttackSwipe.Spawn(this, GlobalPosition + aim * gap, aim);

				foreach (Area2D area in AttackBox.GetOverlappingAreas())
				{
					if (area is Hitbox box && box.Owner is Playable character)
					{
						if (character != Possessed && character.CharacterType != Playable.Type.Employee && character.CharacterType != Playable.Type.Customer)
						{
							character.Damage(1);
							character.EnemyStateMachine.ChangeState(character.EnemyStateMachine.LookForTarget);

							Vector2 direction = (character.GlobalPosition - Possessed.GlobalPosition).Normalized();
							character.Velocity += aim * 300f;
						}
					}
				}
			}

			// controls for specific possessed goes here
			switch (Possessed.CharacterType)
			{
				case (Playable.Type.Employee):
					break;
			}
		}

		// visuals
		UpdateFacing();
		GhostLayerCopy.GlobalTransform = Global.Instance.Main.GhostLayer.GlobalTransform;

		// idk about this effect
		// if (CurrentGridPosition != PreviousGridPosition)
		// {
		// 	if (playableLayer.IsPlayable(CurrentGridPosition))
		// 	{
		// 		CreateTween().TweenProperty(Sprite, "self_modulate:a", finalVal: 0.75f, 0.25);
		// 	}
		// 	else
		// 	{
		// 		CreateTween().TweenProperty(Sprite, "self_modulate:a", finalVal: 0.4f, 0.25);
		// 	}
		// }
		DrawPossesionTargeting = Possessed is null && possesionCandidates.Count > 0 && playableLayer.IsPlayable(CurrentGridPosition);
		DrawAssignmentTargeting = Possessed is not null;
		// maybe check if needed if its too expensive, idk its 1 node doing it its probably fine
		QueueRedraw();
	}

	public override void _Draw()
	{
		base._Draw();

		if (DrawPossesionTargeting)
		{
			var closest = possesionCandidates.MinBy(x => GlobalPosition.DistanceSquaredTo(x.GlobalPosition));
			Vector2 center = PossessionArea.Position + PossessionArea.Circle.Position;

			DrawDashedLine(center, ToLocal(closest.Sprite.GlobalPosition), new Color(0.5f, 0.1f, 0.55f, 0.5f), width: 1);
		}

		if (DrawAssignmentTargeting)
		{
			if (Possessed.Workstation is not null)
			{
				Vector2 center = PossessionArea.Position + PossessionArea.Circle.Position;

				DrawDashedLine(center, ToLocal(Possessed.Workstation.GlobalPosition), new Color(0.1f, 0.55f, 0.25f, 0.5f), width: 1);
			}
		}
	}

	public void UpdateFacing()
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

	public bool IsPossessing() => Possessed is not null;
	public void Possess(Playable character)
	{
		character.PossessMe();

		// logic
		Possessed = character;
		GlobalPosition = Possessed.GlobalPosition;
		// look for collision
		SetCollisionMaskValue(1, true);

		// visuals
		Sprite.Visible = false;
		ToggleWorkstationCircles(true);
	}

	public void UnPossess()
	{
		Possessed.UnPossessMe();
		
		// logic
		Possessed = null;
		// turn off collision
		SetCollisionMaskValue(1, false);

		// visuals
		Sprite.Visible = true;
		ToggleWorkstationCircles(false);
	}

	private void OnAreaEntered(Area2D area)
	{
		if (area is PossessionArea a && a.Owner is Playable character)
		{
			if (!character.Possessable) return;
			if (!possesionCandidates.Contains(character)) possesionCandidates.Add(character);
		}
	}

	private void OnAreaExited(Area2D area)
	{
		if (area is PossessionArea a && a.Owner is Playable character)
		{
			if (!character.Possessable) return;
			if (possesionCandidates.Contains(character)) possesionCandidates.Remove(character);
		}
	}

	private void CleanPossessionCandidates()
	{
		// needed for if employee despawns in range of player possesion
		possesionCandidates.RemoveAll(character => !IsInstanceValid(character) || character.IsQueuedForDeletion());
	}

	public void ToggleWorkstationCircles(bool on)
	{
		foreach (Workstation station in GetTree().GetNodesInGroup(Global.NodeGroup.Workstation.ToString()).OfType<Workstation>().ToList())
		{
			if (on)
			{
				station.Circle.Show();
			}
			else
			{
				station.Circle.Hide();
			}
		}
	}
}
