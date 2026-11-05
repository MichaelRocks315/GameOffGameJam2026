using System;
using Godot;

public partial class Debug : Control
{
	public FoldableContainer foldable;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		foldable = this.GetNode<FoldableContainer>("%Foldable");
		foldable.Folded = true;
		foldable.FocusMode = FocusModeEnum.None;

		foreach (FoldableContainer fc in Global.FindAllOfType<FoldableContainer>(this))
		{
			fc.Folded = true;
			fc.FocusMode = FocusModeEnum.None;

			foreach (Control child in Global.FindAllOfType<Control>(fc))
			{
				child.FocusMode = FocusModeEnum.None;
			}
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
