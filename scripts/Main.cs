using System;
using Godot;
using ui.user_interface;

public partial class Main : Node2D
{
	public PlayableLayer PlayableLayer { get; private set; }
	public bool DrawPlayableArea { get; set; } = false;
	private bool needs_draw_update = true;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Global.Instance.AttachMain(this);
		UserInterface.Instance.Logic = this;

		PlayableLayer = GetNode<PlayableLayer>("%PlayableLayer");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (needs_draw_update)
		{
			QueueRedraw();
			needs_draw_update = false;
		}
	}

	public void DrawUpdate()
	{
		needs_draw_update = true;
	}

	public override void _Draw()
	{
		if (DrawPlayableArea)
		{
			foreach (Vector2I coordinate in PlayableLayer.GetUsedCells())
			{
				var col = new Color(0, 1, 0, 0.95f);
				if (PlayableLayer.AStar.IsPointSolid(coordinate))
				{
					col = new Color(1, 0, 0, 0.95f);
				}

				// transformation: playable_layer local -> global -> this local
				Vector2 localCenter = ToLocal(PlayableLayer.ToGlobal(PlayableLayer.MapToLocal(coordinate)));
				Vector2 tileSize = Global.TILE_SIZE;

				DrawRect(new Rect2(localCenter - tileSize / 2f, tileSize), col);
			}
		}
	}
}
