using System;
using System.Collections.Generic;
using Godot;

public partial class PlayableLayer : TileMapLayer
{
	public AStarGrid2D AStar { get; private set; }
	private PackedScene workstation_scene = GD.Load<PackedScene>("res://scenes/workstation.tscn");
	private static readonly Vector2I[] directions = [new(0, 1), new(1, 0), new(-1, 0), new(0, -1), new(1, 1), new(1, -1), new(-1, 1), new(-1, -1)];

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AStar = new()
		{
			CellSize = (Vector2)Global.TILE_SIZE,
			CellShape = AStarGrid2D.CellShapeEnum.Square,
			Region = GetUsedRect(),
			DiagonalMode = AStarGrid2D.DiagonalModeEnum.OnlyIfNoObstacles,
			DefaultComputeHeuristic = AStarGrid2D.Heuristic.Chebyshev,
			DefaultEstimateHeuristic = AStarGrid2D.Heuristic.Chebyshev
		};
		AStar.Update();

		Rect2I region = AStar.Region;
		for (int x = region.Position.X; x < region.End.X; x++)
		{
			for (int y = region.Position.Y; y < region.End.Y; y++)
			{
				var cell = new Vector2I(x, y);
				if (!IsPlayable(cell))
				{
					AStar.SetPointSolid(cell);
				}

				// cells closer to wall are weighted more
				foreach (Vector2I dir in new[] { Vector2I.Up, Vector2I.Down, Vector2I.Left, Vector2I.Right })
				{
					if (!AStar.IsInBoundsv(cell + dir) || AStar.IsPointSolid(cell + dir))
					{
						AStar.SetPointWeightScale(cell, 1f);
						break;
					}
				}
			}
		}
	}

	public bool IsPlayable(Vector2I coordinate) => GetCellTileData(coordinate)?.GetCustomData("Playable").AsBool() ?? false;

	public Queue<Vector2I> FindPath(Vector2I from, Vector2I to)
	{
		Queue<Vector2I> path = new();
		// if not in bounds or playable, no path
		if (!AStar.IsInBoundsv(from) || !AStar.IsInBoundsv(to) || !IsPlayable(to))
		{
			return path;
		}

		Godot.Collections.Array<Vector2I> idPath = AStar.GetIdPath(from, to);
		for (int i = 0; i < idPath.Count; i++)
		{
			path.Enqueue(idPath[i]);
		}
		return path;
	}
	public Vector2I TileAt(Vector2 global_position) => LocalToMap(ToLocal(global_position));
}
