using System;
using System.Collections.Generic;
using System.Linq;
using game.scripts.logic;
using Godot;

public abstract class CustomerState(Playable character) : State<CustomerState>
{
	protected Playable Character { get; } = character;
	// orders can go here
}

public partial class CustomerAI : Node2D
{
	[Export]
	public double OrderDuration { get; private set; } = 10;
	public double EatDuration { get; private set; } = 10;
	[Export]
	public bool Direction { get; private set; } = false;

	public override void _Ready()
	{
	}

	public StateMachine<CustomerState> Init(Playable character)
	{
		var enterRestaurant = new EnterRestaurant(character);
		var goToStation = new GoToStation(character);
		var orderAtStation = new OrderAtStation(character, OrderDuration);
		var waitForOrder = new WaitForOrder(character);
		var eatingFood = new EatingFood(character, EatDuration);
		var exitRestaurant = new ExitRestaurant(character);

		enterRestaurant.Next = orderAtStation;
		goToStation.Next = orderAtStation;
		orderAtStation.Next = waitForOrder;
		waitForOrder.Next = eatingFood;
		eatingFood.Next = exitRestaurant;

		return new StateMachine<CustomerState>(enterRestaurant);
	}

	public class EnterRestaurant(Playable character) : CustomerState(character)
	{
		public override void Enter()
		{
			Character.PathfindCustomerStation();
		}

		public override void Update(double delta)
		{
			Character.FollowPath(delta);
		}

		public override void Exit()
		{
			// sit down
			Character.CustomerStation.SeatsManager.AddToSeat(Character);
		}

		public override bool IsComplete => Character.NavigationPath.Count == 0;
	}

	public class GoToStation(Playable character) : CustomerState(character)
	{
		public override void Enter()
		{
			Character.PathfindCustomerStation();
		}

		public override void Update(double delta)
		{
			Character.FollowPath(delta);
		}

		public override bool IsComplete => Character.NavigationPath.Count == 0;
	}

	public class OrderAtStation(Playable character, double duration) : CustomerState(character)
	{
		public double timer;
		public override void Enter()
		{
			// logic
			timer = 0;
			Character.IsSeated = true;
		}
		// can fill visuals based on progress
		public override void Update(double delta)
		{
			timer += delta;
		}

		public override void Exit()
		{
			// random order enum
			Character.orderType = (Playable.OrderType)GD.RandRange(0, 2);
			Global.Instance.Main.CustomerManager.Orders.Enqueue(Character);
			Character.OrderServed = false;
		}

		public override bool IsComplete => timer >= duration;
	}

	public class WaitForOrder(Playable character) : CustomerState(character)
	{
		public int MaxWaitTime = 30;
		public Timer TimeoutTimer = new Timer();
		public override void Enter()
		{
			TimeoutTimer.WaitTime = MaxWaitTime;
			TimeoutTimer.Timeout += WaitTooLong;
			character.AddChild(TimeoutTimer);
			TimeoutTimer.Start();

		}
		public override bool IsComplete => Character.OrderServed == true;

		public override void Update(double delta) { }


		//TODO this should be in CustomerManager instead but honest to god i have no clue how to get a reference to
		public void WaitTooLong()
		{
			//I dont love doing this here
			//GD.Print("Waited too long");
			character.Happiness--;
		}

		public override void Exit()
		{
			TimeoutTimer.Stop();
			Character.OrderServed = false;
		}
	}

	public class EatingFood(Playable character, double duration) : CustomerState(character)
	{
		public double timer;

		public override void Enter()
		{
			// logic
			timer = 0;
		}
		// can fill visuals based on progress
		public override void Update(double delta)
		{
			timer += delta;
		}

		public override void Exit()
		{
			// generate clutter
			PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
			var tiles = playableLayer.PlayableTilesAround(Character.CustomerStation.GridCoordinate, 3);
			var trash_tile = tiles[GD.RandRange(0, tiles.Count - 1)];
			Global.Instance.Main.CustomerManager.LeaveReview(character);
			Global.Instance.Main.CustomerManager.SpawnTrash(trash_tile);

			// TODO: connect it to score
		}

		public override bool IsComplete => timer >= duration;
	}

	public class ExitRestaurant(Playable character) : CustomerState(character)
	{
		public override void Enter()
		{
			PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
			Vector2I ExitTile = playableLayer.TileAt(Global.Instance.Main.CustomerManager.GetRandomExitGP());
			Character.GlobalPosition = Character.CustomerStation.Pathfinder.GlobalPosition;
			Character.NavigationPath = playableLayer.FindPath(Character.CustomerStation.GridCoordinate, ExitTile);

			Character.IsSeated = false;
		}

		public override void Update(double delta)
		{
			Character.FollowPath(delta);
		}

		public override void Exit()
		{
			Global.Instance.Main.CustomerManager.DespawnCustomer(Character);
		}

		public override bool IsComplete => Character.NavigationPath.Count == 0;
	}
}
