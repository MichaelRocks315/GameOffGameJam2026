using System;
using System.Collections.Generic;
using Arch.Core;
using Godot;

public partial class Playable : CharacterBody2D
{
	public Entity Entity { get; set; }
	public Sprite2D sprite;
	public Control PossessionIndicator { get; private set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();
		var entity = Global.Instance.World.Create(
			new NodeRef { Node = this },
			new Behavior { Team = Team.Neutral },
			new Health { Value = 100 }
		);
		Entity = entity;

		sprite = GetNode<Sprite2D>("%Sprite");
		PossessionIndicator = GetNode<Control>("%PossessionIndicator");
		PossessionIndicator.Visible = false;
	}
}
