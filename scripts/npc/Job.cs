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
	public double TestWorkDuration { get; private set; } = 3.0;
	[Export]
	public double ServerWorkAtStationDuration { get; private set; } = 5.0;
	[Export]
	public double ServerAtTableDuration { get; private set; } = 2.0;
	[Export]
	public bool Direction { get; private set; } = false;
	public Path2D Path { get; private set; }

	public override void _Ready()
	{
		Path = GetNode<Path2D>("%Path");
	}

	public StateMachine<JobState> InitTest(Playable character)
	{
		var goToWorkstation = new GoToWorkstation(character);
		var workAtStation = new WorkAtStation(character, TestWorkDuration);
		var walkLine = new WalkLine(character, Path, Direction);

		goToWorkstation.Next = workAtStation;
		workAtStation.Next = walkLine;
		walkLine.Next = goToWorkstation;

		return new StateMachine<JobState>(goToWorkstation);
	}

	public StateMachine<JobState> Server(Playable character)
	{
		var context = new ServerContext();

		var goToWorkstation = new GoToWorkstation(character);
		var workAtStation = new WorkAtStation(character, ServerWorkAtStationDuration);
		var serveCustomer = new ServeCustomer(character, context);
		var atTable = new AtTable(character, context, ServerAtTableDuration);

		goToWorkstation.Next = workAtStation;
		workAtStation.Next = serveCustomer;
		serveCustomer.Next = atTable;
		atTable.Next = goToWorkstation;

		return new StateMachine<JobState>(goToWorkstation);
	}

	public class GoToWorkstation(Playable character) : JobState(character)
	{
		public override void Enter()
		{
			Character.PathfindWorkstation();
		}

		public override void Update(double delta)
		{
			Character.FollowPath(delta);

			Global.UpdateSpriteOnVelocity(Character);

			if (Character.CurrentAnimation != "walk")
			{
				Character.UpdateAnimation("walk");
			}
		}

		public override bool IsComplete => Character.NavigationPath.Count == 0;
	}

	public class WorkAtStation(Playable character, double duration) : JobState(character)
	{
		private double timer;
		public override void Enter()
		{
			// logic
			timer = 0;
		}
		public override void Update(double delta)
		{
			timer += delta;

			if (Character.CurrentAnimation != "idle")
			{
				Character.UpdateAnimation("idle");
			}
		}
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
		}

		public override void Update(double delta)
		{
			Character.FollowPath(delta);

			Global.UpdateSpriteOnVelocity(Character);

			if (Character.CurrentAnimation != "walk")
			{
				Character.UpdateAnimation("walk");
			}
		}

		public override void Exit() { }

		public override bool IsComplete => Character.NavigationPath.Count == 0;
	}

	public class ServerContext
	{
		public Playable Customer { get; set; }
	}


	public class ServeCustomer(Playable character, ServerContext context) : JobState(character)
	{
		private bool customerFound;
		public override void Enter()
		{
			customerFound = false;
			Character.NavigationPath.Clear();
		}

		public override void Update(double delta)
		{
			if (!customerFound && Global.Instance.Main.CustomerManager.Orders.Count > 0)
			{
				Playable customer = Global.Instance.Main.CustomerManager.Orders.Dequeue(); PlayableLayer PlayableLayer = Global.Instance.Main.PlayableLayer;
				Vector2I from = PlayableLayer.TileAt(Character.GlobalPosition);
				Vector2I to = customer.CustomerStation.GridCoordinate;

				Character.NavigationPath = PlayableLayer.FindPath(from, to);
				context.Customer = customer;
				customerFound = true;
			}
			Character.FollowPath(delta);

			Global.UpdateSpriteOnVelocity(Character);

			if (Character.CurrentAnimation != "walk")
			{
				Character.UpdateAnimation("walk");
			}
		}

		public override void Exit()
		{
			customerFound = false;
		}

		public override bool IsComplete => Character.NavigationPath.Count == 0 && customerFound == true;
	}

	public class AtTable(Playable character, ServerContext context, double duration) : JobState(character)
	{
		private double timer;
		public override void Enter()
		{
			// logic
			timer = 0;
		}
		public override void Update(double delta)
		{
			timer += delta;


			if (Character.CurrentAnimation != "idle")
			{
				Character.UpdateAnimation("idle");
			}
		}
		public override void Exit()
		{
			context.Customer.OrderServed = true;
			context.Customer = null;
		}
		public override bool IsComplete => timer >= duration;
	}
}
