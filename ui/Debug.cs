using System;
using Godot;

public partial class Debug : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.GetNode<FoldableContainer>("%Foldable").Folded = true;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
