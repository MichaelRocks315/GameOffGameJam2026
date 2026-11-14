using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class Player : CharacterBody2D
{
	[Export]
	public float speed = 200f;
	[Export]
	public float acceleration = 1000f;
	[Export]
	public float friction = 2000f;

	public AnimatedSprite2D Sprite { get; private set; }
	public Vector2I PreviousGridPosition { get; private set; } = Vector2I.Zero;
	public Vector2I CurrentGridPosition { get; private set; } = Vector2I.Zero;

	// possession
	public Playable Possessed { get; set; }
	public Area2D PossessionArea { get; private set; }
	private readonly List<Playable> possesionCandidates = [];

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
		PossessionArea = GetNode<Area2D>("%PossessionArea");
		PossessionArea.AreaEntered += OnAreaEntered;
		PossessionArea.AreaExited += OnAreaExited;
	}

	public override void _PhysicsProcess(double delta)
	{
		PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
		PreviousGridPosition = CurrentGridPosition;
		CurrentGridPosition = playableLayer.TileAt(GlobalPosition);

		// movement
		Vector2 input_dir = Input.GetVector(
			Global.UserControls.MoveDown.ToString(),
			 Global.UserControls.MoveRight.ToString(),
			Global.UserControls.MoveUp.ToString(),
			Global.UserControls.MoveLeft.ToString()
		);

		if (input_dir != Vector2.Zero)
		{
			this.Velocity = this.Velocity.MoveToward(input_dir * speed, acceleration * (float)delta);
			Sprite.Animation = "walk";
			Sprite.Play();
		}
		else
		{
			this.Velocity = this.Velocity.MoveToward(Vector2.Zero, friction * (float)delta);
			Sprite.Animation = "idle";
			Sprite.Play();
		}
		Global.UpdateSpriteOnVelocity(Sprite, this.Velocity, speed);


		this.MoveAndSlide();

		// possession 

		// todo, check if in playable area to allow picking up
		if (Input.IsActionJustPressed(Global.UserControls.Possess.ToString()))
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
				GD.Print("Attack");
			}

			// controls for specific possessed goes here
			switch (Possessed.CharacterType)
			{
				case (Playable.Type.Employee):
					break;
			}
		}
	}

	public bool IsPossessing() => Possessed is not null;
	public void Possess(Playable character)
	{
		character.PossessMe();

		// logic
		Possessed = character;
		// look for collision
		SetCollisionMaskValue(1, true);

		// visuals
		Sprite.Visible = false;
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
}
