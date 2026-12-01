using System;
using System.Collections.Generic;
using System.Linq;
using game.scripts.logic;
using Godot;

public abstract class EmployeeState(Playable character) : State<EmployeeState>
{
	protected Playable Character { get; } = character;
}

public partial class EmployeeAI : Node2D
{
	[Export]
	public double TestWorkDuration { get; private set; } = 3.0;
	[Export]
	public double ServerWorkAtStationDuration { get; private set; } = 5.0;
	[Export]
	public double ServerAtTableDuration { get; private set; } = 2.0;
	[Export]
	public int JanitorMaxTrash { get; private set; } = 10;
	[Export]
	public bool Direction { get; private set; } = false;
	public Path2D Path { get; private set; }

	public override void _Ready()
	{
		Path = GetNode<Path2D>("%Path");
	}

	public StateMachine<EmployeeState> InitTest(Playable character)
	{
		var goToWorkstation = new GoToWorkstation(character);
		var workAtStation = new WorkAtStation(character, TestWorkDuration);
		var walkLine = new WalkLine(character, Path, Direction);

		goToWorkstation.Next = workAtStation;
		workAtStation.Next = walkLine;
		walkLine.Next = goToWorkstation;

		return new StateMachine<EmployeeState>(goToWorkstation);
	}

	public StateMachine<EmployeeState> Server(Playable character)
	{
		var context = new ServerContext();

		var goToWorkstation = new GoToWorkstation(character);
		var workAtStation = new WorkAtStation(character, ServerWorkAtStationDuration);
		var serveCustomer = new ServeCustomer(character, context, goToWorkstation);
		var atTable = new AtTable(character, context, ServerAtTableDuration);

		goToWorkstation.Next = workAtStation;
		workAtStation.Next = serveCustomer;
		serveCustomer.Next = atTable;
		atTable.Next = goToWorkstation;

		return new StateMachine<EmployeeState>(goToWorkstation);
	}

	public StateMachine<EmployeeState> Janitor(Playable character)
	{
		var goToWorkstation = new GoToWorkstation(character);
		var waitForTrash = new WaitForTrash(character);
		var cleanTrash = new CleanTrash(character, JanitorMaxTrash);

		goToWorkstation.Next = waitForTrash;
		waitForTrash.Next = cleanTrash;
		cleanTrash.Next = goToWorkstation;

		return new StateMachine<EmployeeState>(goToWorkstation);
	}

	public StateMachine<EmployeeState> Condiments(Playable character)
	{
		var goToWorkstation = new GoToWorkstation(character);
		var workAtStation = new WorkAtStation(character, 1);
		var waitForCustomer = new WaitForCustomer(character);
		var serveCondiments = new ServeCondiments(character);

		goToWorkstation.Next = workAtStation;
		workAtStation.Next = waitForCustomer;
		waitForCustomer.Next = serveCondiments;
		serveCondiments.Next = goToWorkstation;

		return new StateMachine<EmployeeState>(goToWorkstation);
	}

	public class GoToWorkstation(Playable character) : EmployeeState(character)
	{
		public override void Enter()
		{
			Character.PathfindWorkstation();
		}

		public override void Update(double delta)
		{
			Character.FollowPath(delta);
		}

		public override bool IsComplete => Character.NavigationPath.Count == 0;
	}

	public class WorkAtStation(Playable character, double duration) : EmployeeState(character)
	{
		private double timer;
		public override void Enter()
		{
			// logic
			timer = 0;
			Character.GlobalPosition = Character.Workstation.Pathfinder.GlobalPosition;
		}
		public override void Update(double delta)
		{
			timer += delta;
		}
		public override bool IsComplete => timer >= duration;
	}

	public class WalkLine(Playable character, Path2D path, bool direction = false) : EmployeeState(character)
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
		}

		public override void Exit() { }

		public override bool IsComplete => Character.NavigationPath.Count == 0;
	}

	public class ServerContext
	{
		public Playable Customer { get; set; }
	}


	public class ServeCustomer(Playable character, ServerContext context, EmployeeState goToWorkStation) : EmployeeState(character)
	{
		private EmployeeState gtw = goToWorkStation;
		private double timer;
		public ServerContext context = context;
		private bool customerFound;
		public override void Enter()
		{
			timer = 0;
			customerFound = false;
			Character.NavigationPath.Clear();
		}

		public override void Update(double delta)
		{
			timer += delta;

			if (!customerFound && Global.Instance.Main.CustomerManager.Orders.Count > 0)
			{
				WorkstationManager workstationManager = Global.Instance.Main.WorkstationManager;
				CustomerManager customerManager = Global.Instance.Main.CustomerManager;
				PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;

				// peek to see if allowed to serve
				Playable customer = customerManager.Orders.Peek();
				if (customer.orderType is Playable.OrderType.Burger)
				{
					if (workstationManager.Burgers > 0)
					{
						workstationManager.Burgers -= 1;
					}
					else
					{
						return;
					}
				}
				else if (customer.orderType is Playable.OrderType.Fries)
				{
					if (workstationManager.Fries > 0)
					{
						workstationManager.Fries -= 1;
					}
					else
					{
						return;
					}
				}
				else if (customer.orderType is Playable.OrderType.BurgerAndFries)
				{
					if (workstationManager.Burgers > 0 && workstationManager.Fries > 0)
					{
						workstationManager.Burgers -= 1;
						workstationManager.Fries -= 1;
					}
					else
					{
						return;
					}
				}
				customerManager.Orders.Dequeue();
				Vector2I from = playableLayer.TileAt(Character.GlobalPosition);
				Vector2I to = customer.CustomerStation.GridCoordinate;

				Character.NavigationPath = playableLayer.FindPath(from, to);
				context.Customer = customer;
				customerFound = true;
			}
			Character.FollowPath(delta);

			if (!customerFound && timer >= 5)
			{
				Character.JobStateMachine.ChangeState(gtw);
			}
		}

		public override void Exit()
		{
			customerFound = false;
		}

		public override bool IsComplete => Character.NavigationPath.Count == 0 && customerFound == true;
	}

	public class AtTable(Playable character, ServerContext context, double duration) : EmployeeState(character)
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
		}
		public override void Exit()
		{
			context.Customer.OrderServed = true;
			context.Customer = null;
		}
		public override bool IsComplete => timer >= duration;
	}

	public class WaitForTrash(Playable character) : EmployeeState(character)
	{
		public override bool IsComplete => Global.Instance.Main.CustomerManager.Trash.Count > 0;
	}

	public class CleanTrash(Playable character, int max) : EmployeeState(character)
	{
		Trash trash;
		private int count;
		public override void Enter()
		{
			Character.Possessable = false;
			trash = null;
			count = 0;
			Character.NavigationPath.Clear();
		}

		public override void Update(double delta)
		{
			CustomerManager customerManager = Global.Instance.Main.CustomerManager;
			PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;

			if (trash is null)
			{
				if (customerManager.Trash.Count > 0) trash = customerManager.Trash.Dequeue();

				if (trash is not null)
				{
					Character.NavigationPath = playableLayer.FindPath(Character.CurrentGridPosition, playableLayer.TileAt(trash.GlobalPosition));
					if (Character.NavigationPath.Count > 1) Character.NavigationPath.Dequeue();
				}
			}

			Character.FollowPath(delta);

			if (trash is not null && Character.NavigationPath.Count == 0)
			{
				trash.QueueFree();
				trash = null;
				count++;
			}
		}

		public override void Exit()
		{
			Character.Possessable = true;
			// if player possesses during pickup
			if (trash is not null && !trash.IsQueuedForDeletion())
			{
				Global.Instance.Main.CustomerManager.Trash.Enqueue(trash);
			}
			Character.NavigationPath.Clear();
		}

		public override bool IsComplete => count >= max || (trash is null && Global.Instance.Main.CustomerManager.Trash.Count == 0);
	}

	public class ServeCondiments(Playable character) : EmployeeState(character)
	{
		int currentIndex;
		CustomerStation station;
		public override void Enter()
		{
			currentIndex = 0;
			station = null;
			Character.NavigationPath.Clear();
		}

		public override void Update(double delta)
		{
			CustomerManager customerManager = Global.Instance.Main.CustomerManager;
			PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;

			if (station is null)
			{
				station = customerManager.Stations[currentIndex];
				if (station.currentCustomers.Any(c => c.CustomerStateMachine.Current is CustomerAI.EatingFood or CustomerAI.OrderAtStation))
				{
					Character.NavigationPath = playableLayer.FindPath(Character.CurrentGridPosition, station.GridCoordinate);
				}
				else
				{
					station = null;
					currentIndex++;
				}
			}

			Character.FollowPath(delta);

			if (station is not null && Character.NavigationPath.Count == 0)
			{
				foreach (Playable character in customerManager.Stations[currentIndex].currentCustomers)
				{
					if (character.CustomerStateMachine.Current is CustomerAI.OrderAtStation s1)
					{
						GD.Print($"before:{s1.timer}");
						s1.timer += 5f;
						GD.Print($"after:{s1.timer}");
					}
					if (character.CustomerStateMachine.Current is CustomerAI.EatingFood s2)
					{
						GD.Print($"before:{s2.timer}");
						s2.timer += 3f;
						GD.Print($"after:{s2.timer}");
					}
				}

				station = null;
				currentIndex++;
			}
		}

		public override void Exit()
		{
			// if player possesses during pickup
			station = null;
			Character.NavigationPath.Clear();
		}

		public override bool IsComplete => currentIndex >= Global.Instance.Main.CustomerManager.Stations.Count - 1;
	}

	public class WaitForCustomer(Playable character) : EmployeeState(character)
	{
		public override bool IsComplete => Global.Instance.Main.CustomerManager.Stations.Any(s => s.currentCustomers.Any(c => c.CustomerStateMachine.Current is CustomerAI.OrderAtStation or CustomerAI.EatingFood));
	}
}
