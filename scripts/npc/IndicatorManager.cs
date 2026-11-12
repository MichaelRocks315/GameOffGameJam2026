using System;
using Godot;

public partial class IndicatorManager : Node2D
{
	public Sprite2D PossessionIndicator { get; private set; }
	public Sprite2D QuestionIndicator { get; private set; }
	public Sprite2D EatingIndicator { get; private set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		PossessionIndicator = GetNode<Sprite2D>("%PossessionIndicator");
		QuestionIndicator = GetNode<Sprite2D>("%QuestionIndicator");
		EatingIndicator = GetNode<Sprite2D>("%EatingIndicator");
	}

	public void Reset()
	{
		var indicators = Global.FindAllOfType<Sprite2D>(this);
		foreach (Sprite2D indicator in indicators)
		{
			indicator.Visible = false;
		}
	}

	public void MakeVisible(Sprite2D indicator)
	{
		Reset();
		indicator.Visible = true;
	}
}
