using System;
using System.Collections.Generic;
using game.scripts.logic;
using Godot;

public abstract class JobState(Playable character) : State<JobState>
{
	protected Playable Character { get; } = character;
}

public partial class Job : Node2D
{
	[Export]
	public double WorkDuration { get; private set; } = 3.0;
	[Export]
	public bool Direction { get; private set; } = false;
	public Path2D Path { get; private set; }

	public override void _Ready()
	{
		Path = GetNode<Path2D>("%Path");
	}

	public StateMachine<JobState> Init(Playable character)
	{
		var goToWorkstation = new GoToWorkstation(character);
		var workAtStation = new WorkAtStation(character, WorkDuration);
		var walkLine = new WalkLine(character, Path, Direction);

		goToWorkstation.Next = workAtStation;
		workAtStation.Next = walkLine;
		walkLine.Next = goToWorkstation;

		return new StateMachine<JobState>(goToWorkstation);
	}

	public class GoToWorkstation(Playable character) : JobState(character)
	{
		public override void Enter() => Character.PathfindWorkstation();

		public override void Update(double delta) { }

		public override bool IsComplete => Character.NavigationPath.Count == 0;
	}

	public class WorkAtStation(Playable character, double duration) : JobState(character)
	{
		private double timer;
		public override void Enter()
		{
			// logic
			timer = 0;

			// visuals
			Character.Sprite.Animation = "idle";
			Character.Sprite.Play();
		}
		public override void Update(double delta) => timer += delta;
		public override bool IsComplete => timer >= duration;
	}

	public class WalkLine(Playable character, Path2D path, bool direction = false) : JobState(character)
	{
		public override void Enter()
		{
			// logic
			PlayableLayer PlayableLayer = Global.Instance.Main.PlayableLayer;
			Vector2I from = PlayableLayer.TileAt(Character.GlobalPosition);

			List<Vector2I> tiles = [];

			int count = path.Curve.PointCount;

			for (int i = 0; i < count; i++)
			{
				int index = direction ? count - 1 - i : i;

				// transformation: Line local -> global -> PlayableLayer local
				Vector2I to = PlayableLayer.TileAt(path.ToGlobal(path.Curve.GetPointPosition(index)));

				// build path of tiles for each in between point
				foreach (Vector2I tile in PlayableLayer.FindPath(from, to))
				{
					if (tiles.Count == 0 || tiles[tiles.Count - 1] != tile)
					{
						tiles.Add(tile);
					}
				}
				from = to;
			}
			Character.NavigationPath = new(tiles);

			// visuals
			Character.Sprite.Animation = "walk";
			Character.Sprite.Play();
		}

		public override void Update(double delta) { }


		public override void Exit()
		{
			// visuals
			Character.Sprite.Stop();
		}

		public override bool IsComplete => Character.NavigationPath.Count == 0;
	}
}