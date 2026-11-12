using System;
using System.Collections.Generic;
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
	[Export]
	public bool Direction { get; private set; } = false;

	public override void _Ready()
	{
	}

	public StateMachine<CustomerState> Init(Playable character)
	{
		var goToStation = new GoToStation(character);
		var orderAtStation = new OrderAtStation(character, OrderDuration);
		var waitForOrder = new WaitForOrder(character);

		goToStation.Next = orderAtStation;
		orderAtStation.Next = waitForOrder;
		waitForOrder.Next = goToStation;

		return new StateMachine<CustomerState>(goToStation);
	}

	public class GoToStation(Playable character) : CustomerState(character)
	{
		public override void Enter() => Character.PathfindCustomerStation();

		public override void Update(double delta) { }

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
		public override void Update(double delta) => timer += delta;

		public override void Exit()
		{
			Character.OrderServed = false;
		}

		public override bool IsComplete => timer >= duration;
	}

	public class WaitForOrder(Playable character) : CustomerState(character)
	{
		public override bool IsComplete => Character.OrderServed == true;

		public override void Exit()
		{
			Character.OrderServed = false;
		}
	}
}