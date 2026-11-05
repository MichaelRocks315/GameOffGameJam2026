using System;
using Godot;

public partial class Colliders : CheckButton
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Toggled += Collisions;
		ButtonPressed = GetTree().DebugCollisionsHint;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void Collisions(bool state)
	{
		GetTree().DebugCollisionsHint = state;
		RedrawShapes(GetTree().Root, state);
	}

	private static void RedrawShapes(Node node, bool on)
	{
		switch (node)
		{
			case CollisionShape2D or CollisionPolygon2D:
				((CanvasItem)node).QueueRedraw();
				break;
			case TileMap map:
				map.CollisionVisibilityMode = on
					? TileMap.VisibilityMode.ForceShow
					: TileMap.VisibilityMode.ForceHide;
				break;
		}

		foreach (Node child in node.GetChildren())
			RedrawShapes(child, on);
	}
}



