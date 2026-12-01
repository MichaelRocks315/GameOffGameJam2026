using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using game.ui.user_interface;
using Godot;

public partial class Main : Node2D
{
	public PlayableLayer PlayableLayer { get; private set; }
	public TileMapLayer GhostLayer { get; private set; }
	public CustomerManager CustomerManager { get; private set; }
	public WorkstationManager WorkstationManager { get; private set; }
	public EnemyManager EnemyManager { get; private set; }
	public bool DrawPlayableArea { get; set; } = false;
	public bool DrawDebugNavigationPaths { get; set; } = false;
	public bool DrawDebugJobPaths { get; set; } = false;
	public bool DrawDebugEntityInfo { get; set; } = false;
	public bool DrawDebugLOSInfo { get; set; } = false;
	public bool DrawDebugEnemyAreaInfo { get; set; } = false;

	private bool needs_draw_update = true;
	private readonly List<Vector2[]> debugNavigationPaths = [];
	private readonly List<List<Vector2I>> debugJobPaths = [];

	public override void _EnterTree()
	{
		Global.Instance.AttachMain(this);

		UserInterface.Instance.Logic = this;
		UserInterface.Instance.Show();
		UserInterface.Instance.GetNode<Control>("%Debug").Hide();

		PlayableLayer = GetNode<PlayableLayer>("%PlayableLayer");
		GhostLayer = GetNode<TileMapLayer>("%GhostLayer");
		CustomerManager = GetNode<CustomerManager>("%CustomerManager");
		WorkstationManager = GetNode<WorkstationManager>("%WorkstationManager");
		EnemyManager = GetNode<EnemyManager>("%EnemyManager");
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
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
		var playables = GetTree().GetNodesInGroup(Global.NodeGroup.Playable.ToString()).OfType<Playable>().ToList();
		var workstations = GetTree().GetNodesInGroup(Global.NodeGroup.Workstation.ToString()).OfType<Workstation>().ToList();

		// draw order is top to bottom of func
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

		if (DrawDebugJobPaths)
		{
			debugJobPaths.Clear();

			foreach (Workstation workstation in workstations)
			{
				if (workstation.EmployeeAI.Path.Curve.PointCount == 0) continue;
				List<Vector2I> tiles = [];

				int count = workstation.EmployeeAI.Path.Curve.PointCount;
				for (int i = 0; i < count; i++)
				{
					if (i == 0) continue;

					// transformation: Line local -> global -> PlayableLayer local
					Vector2I from = PlayableLayer.TileAt(workstation.EmployeeAI.Path.ToGlobal(workstation.EmployeeAI.Path.Curve.GetPointPosition(i - 1)));
					// transformation: Line local -> global -> PlayableLayer local
					Vector2I to = PlayableLayer.TileAt(workstation.EmployeeAI.Path.ToGlobal(workstation.EmployeeAI.Path.Curve.GetPointPosition(i)));

					// build path of tiles for each in between point
					foreach (Vector2I tile in PlayableLayer.FindPath(from, to))
					{
						if (tiles.Count == 0 || tiles[tiles.Count - 1] != tile)
						{
							tiles.Add(tile);
						}
					}
				}

				// draw end of line to start
				// transformation: Line local -> global -> PlayableLayer local
				Vector2I ending_point = PlayableLayer.TileAt(workstation.EmployeeAI.Path.ToGlobal(workstation.EmployeeAI.Path.Curve.GetPointPosition(count - 1)));
				// transformation: Line local -> global -> PlayableLayer local
				Vector2I starting_point = PlayableLayer.TileAt(workstation.EmployeeAI.Path.ToGlobal(workstation.EmployeeAI.Path.Curve.GetPointPosition(0)));
				foreach (Vector2I tile in PlayableLayer.FindPath(ending_point, starting_point))
				{
					if (tiles.Count == 0 || tiles[tiles.Count - 1] != tile)
					{
						tiles.Add(tile);
					}
				}
				debugJobPaths.Add(tiles);
			}


			// mod list below so its kind of random
			List<Color> colors = [Colors.Blue, Colors.Teal, Colors.Turquoise];
			for (int i = 0; i < debugJobPaths.Count; i++)
			{
				PlayableLayer layer = Global.Instance.Main.PlayableLayer;

				List<Vector2I> path = debugJobPaths[i];
				if (path.Count < 2) continue;

				// convert from list to vector2[] for drawpolyline
				Vector2[] points = new Vector2[path.Count];
				for (int point = 0; point < path.Count; point++)
				{
					// transform is: PlayableLayer local -> Global -> Main local
					points[point] = ToLocal(layer.ToGlobal(layer.MapToLocal(path[point])));
				}

				Color color = colors[i % colors.Count];
				DrawPolyline(points, color, width: 2f);

				foreach (Vector2 point in points)
				{
					DrawCircle(point, 3f, color);
				}
			}
			DrawUpdate();
		}

		if (DrawDebugNavigationPaths)
		{
			debugNavigationPaths.Clear();

			foreach (Playable character in playables)
			{
				if (character.NavigationPath.Count == 0) continue;

				// transform is: PlayableLayer local -> Global -> Main local
				debugNavigationPaths.Add([.. character.NavigationPath.Select(tile => ToLocal(PlayableLayer.ToGlobal(PlayableLayer.MapToLocal(tile))))]);
			}

			// mod list below so its kind of random
			List<Color> colors = [Colors.Yellow, Colors.GreenYellow, Colors.Orange, Colors.OliveDrab, Colors.Red, Colors.DarkRed, Colors.Green, Colors.SeaGreen];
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

		if (DrawDebugEntityInfo)
		{
			Vector2 zoom = GetViewport().GetCamera2D()?.Zoom ?? Vector2.One;
			int size = Mathf.RoundToInt(5 * zoom.X);

			foreach (Playable character in playables)
			{
				string vel = $"Vel: {character.Velocity.Round()}";
				string hp = $"HP: {character.Health}";
				string chartype = $"Type: {character.CharacterType}";
				string job = $"Job: {character.JobStateMachine?.Current?.GetType().Name ?? "None"}";
				string customer = $"Customer: {character.CustomerStateMachine?.Current?.GetType().Name ?? "None"}";
				string enemy = $"Enemy: {character.EnemyStateMachine?.Current?.GetType().Name ?? "None"}";

				string text = vel + "\n" + hp + "\n" + chartype + "\n" + job + "\n" + customer + "\n" + enemy;

				// shrink and draw below chracter
				DrawSetTransform(ToLocal(character.GlobalPosition) + new Vector2(-20, 25), 0, Vector2.One / zoom);
				DrawMultilineString(ThemeDB.FallbackFont, Vector2.Zero, text, HorizontalAlignment.Center, fontSize: size, modulate: Colors.White);
			}
			// reset shrink
			DrawSetTransform(Vector2.Zero, 0, Vector2.One);
			DrawUpdate();
		}

		// los tracers
		if (DrawDebugLOSInfo)
		{
			PhysicsDirectSpaceState2D space = GetWorld2D().DirectSpaceState;

			foreach (Playable character in playables)
			{
				if (character.CharacterType != Playable.Type.Enemy) continue;

				if (character.Target is null) continue;

				PhysicsShapeQueryParameters2D query = new()
				{
					Shape = character.CollisionHitbox.Shape,
					Transform = character.CollisionHitbox.GlobalTransform,
					Motion = character.Target.GlobalPosition - character.GlobalPosition,
					CollisionMask = 1,
					Exclude = [character.GetRid()],
				};
				Vector2 start = ToLocal(character.CollisionHitbox.GlobalPosition);
				Vector2 end = start + query.Motion;
				Vector2 stop = start.Lerp(end, space.CastMotion(query)[0]);
				Color color = space.CastMotion(query)[0] >= 1f ? Colors.Green : Colors.Red;

				DrawLine(start, stop, color, width: 5f);
				DrawLine(stop, end, new Color(color, 0.25f), width: 5f);
				DrawCircle(stop, 3, color);
			}
			DrawUpdate();
		}

		if (DrawDebugEnemyAreaInfo)
		{
			foreach (Playable character in playables)
			{
				if (character.CharacterType != Playable.Type.Enemy) continue;
				Vector2 pos = ToLocal(character.GlobalPosition);

				DrawCircle(pos, character.DetectionRange, new Color(1, 1, 0, 0.6f));
				DrawCircle(pos, character.ScareRange, new Color(1, 0.5f, 0.5f, 0.6f));
			}
			DrawUpdate();
		}
	}
}
