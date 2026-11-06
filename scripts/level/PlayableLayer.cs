using System;
using Godot;

public partial class PlayableLayer : TileMapLayer
{
	public AStarGrid2D AStar { get; private set; }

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
			}
		}
	}

	public bool IsPlayable(Vector2I coordinate) => GetCellTileData(coordinate)?.GetCustomData("Playable").AsBool() ?? false;
}
