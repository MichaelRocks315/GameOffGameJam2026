using System;
using System.Collections.Generic;
using Godot;

public partial class Playable : CharacterBody2D
{
	public Sprite2D sprite;
	public Control PossessionIndicator { get; private set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();

		sprite = GetNode<Sprite2D>("%Sprite");
		PossessionIndicator = GetNode<Control>("%PossessionIndicator");
		PossessionIndicator.Visible = false;
	}
}
