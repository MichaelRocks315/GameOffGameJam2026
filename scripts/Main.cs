using System;
using System.Collections.Generic;
using System.Linq;
using game.ui.user_interface;
using Godot;

public partial class Main : Node2D
{
	public PlayableLayer PlayableLayer { get; private set; }
	public bool DrawPlayableArea { get; set; } = false;
	public bool DrawDebugNavigationPaths { get; set; } = false;
	private bool needs_draw_update = true;
	private readonly List<Vector2[]> debugNavigationPaths = [];


	public override void _EnterTree()
	{
		Global.Instance.AttachMain(this);
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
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

		if (DrawDebugNavigationPaths)
		{
			debugNavigationPaths.Clear();

			var playables = GetChildren().OfType<Playable>().ToList();
			foreach (Playable character in playables)
			{
				if (character.NavigationPath.Count == 0) continue;

				// transform is: PlayableLayer local -> Global -> Main local
				debugNavigationPaths.Add([.. character.NavigationPath.Select(tile => ToLocal(PlayableLayer.ToGlobal(PlayableLayer.MapToLocal(tile))))]);
			}

			// mod list below so its kind of random
			List<Color> colors = [Colors.Yellow, Colors.Blue, Colors.Green];
			for (int i = 0; i < debugNavigationPaths.Count; i++)
			{
				Vector2[] path = debugNavigationPaths[i];
				if (path.Length < 2) continue;

				Color color = colors[i % colors.Count];
				DrawPolyline(path, color, width: 2f);

				foreach (Vector2 point in path)
				{
					DrawCircle(point, 3f, color);
				}
			}

			DrawUpdate();
		}
	}
}
