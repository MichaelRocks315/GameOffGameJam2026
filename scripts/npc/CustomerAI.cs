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
	public double OrderDuration { get; private set; } = 3.0;
	public double EatDuration { get; private set; } = 5.0;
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

		enterRestaurant.Next = orderAtStation;
		goToStation.Next = orderAtStation;
		orderAtStation.Next = waitForOrder;
		waitForOrder.Next = eatingFood;
		eatingFood.Next = orderAtStation;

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
			Global.UpdateSpriteOnVelocity(Character);

			if (Character.CurrentAnimation != "walk")
			{
				Character.UpdateAnimation("walk");
			}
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
			Global.UpdateSpriteOnVelocity(Character);

			if (Character.CurrentAnimation != "walk")
			{
				Character.UpdateAnimation("walk");
			}
		}

		public override bool IsComplete => Character.NavigationPath.Count == 0;
	}

	public class OrderAtStation(Playable character, double duration) : CustomerState(character)
	{
		private double timer;
		public override void Enter()
		{
			// logic
			timer = 0;

		}
		// can fill visuals based on progress
		public override void Update(double delta)
		{
			timer += delta;

			if (Character.IndicatorManager.CurrentVisible != Character.IndicatorManager.QuestionIndicator)
			{
				Character.IndicatorManager.MakeVisible(Character.IndicatorManager.QuestionIndicator);
			}
			if (Character.CurrentAnimation != "idle")
			{
				Character.UpdateAnimation("idle");
			}
		}

		public override void Exit()
		{
			Global.Instance.Main.CustomerManager.Orders.Enqueue(Character);
			Character.OrderServed = false;
			Character.IndicatorManager.Reset();
		}

		public override bool IsComplete => timer >= duration;
	}

	public class WaitForOrder(Playable character) : CustomerState(character)
	{
		public override bool IsComplete => Character.OrderServed == true;

		public override void Update(double delta)
		{

		}

		public override void Exit()
		{
			Character.OrderServed = false;
		}
	}

	public class EatingFood(Playable character, double duration) : CustomerState(character)
	{
		private double timer;
		public override void Enter()
		{
			// logic
			timer = 0;
		}
		// can fill visuals based on progress
		public override void Update(double delta)
		{
			timer += delta;

			if (Character.IndicatorManager.CurrentVisible != Character.IndicatorManager.EatingIndicator)
			{
				Character.IndicatorManager.MakeVisible(Character.IndicatorManager.EatingIndicator);
			}
			if (Character.CurrentAnimation != "idle")
			{
				Character.UpdateAnimation("idle");
			}
		}

		public override void Exit()
		{
			// connect it to score

			Character.IndicatorManager.Reset();
		}

		public override bool IsComplete => timer >= duration;
	}
}