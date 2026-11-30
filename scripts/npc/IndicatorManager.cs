using System;
using Godot;

public partial class IndicatorManager : Node2D
{
	public Sprite2D CurrentVisible { get; set; }
	public Sprite2D PossessionIndicator { get; private set; }
	public Sprite2D QuestionIndicator { get; private set; }
	public Sprite2D EatingIndicator { get; private set; }
	public Sprite2D ScaredIndicator { get; private set; }
	public Sprite2D ScaringIndicator { get; private set; }
	public Sprite2D BurgerIndicator { get; private set; }
	public Sprite2D FriesIndicator { get; private set; }
	public Sprite2D BFIndicator { get; private set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		PossessionIndicator = GetNode<Sprite2D>("%PossessionIndicator");
		QuestionIndicator = GetNode<Sprite2D>("%QuestionIndicator");
		EatingIndicator = GetNode<Sprite2D>("%EatingIndicator");
		ScaredIndicator = GetNode<Sprite2D>("%ScaredIndicator");
		ScaringIndicator = GetNode<Sprite2D>("%ScaringIndicator");
		BurgerIndicator = GetNode<Sprite2D>("%BurgerIndicator");
		FriesIndicator = GetNode<Sprite2D>("%FriesIndicator");
		BFIndicator = GetNode<Sprite2D>("%BFIndicator");
	}

	public void Reset()
	{
		HideAll();
		CurrentVisible = null;
	}

	public void MakeVisible(Sprite2D indicator)
	{
		if (indicator is null)
		{
			Reset();
			return;
		}

		if (indicator == CurrentVisible && indicator.Visible) return;

		HideAll();
		CurrentVisible = indicator;
		CurrentVisible.Visible = true;
	}

	private void HideAll()
	{
		var indicators = Global.FindAllOfType<Sprite2D>(this);
		foreach (Sprite2D indicator in indicators)
		{
			indicator.Visible = false;
		}
	}
}
