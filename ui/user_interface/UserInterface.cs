using System;
using System.Runtime.InteropServices;
using Godot;

namespace ui.user_interface
{
	public enum State
	{
		Play,
		Pause,
	}

	public class StateMachine
	{
		private readonly Control hud;
		private readonly Control pauseMenu;
		private readonly System.Collections.Generic.Dictionary<State, Control> map;
		public State Current_state { get; private set; } = State.Play;

		// constructor
		public StateMachine(Control hud, Control pauseMenu)
		{
			this.hud = hud;
			this.pauseMenu = pauseMenu;

			// initialize all possible states
			map = new System.Collections.Generic.Dictionary<State, Control>()
			{
				{ State.Play, this.hud},
				{ State.Pause, this.pauseMenu},
			};

			ChangeState(State.Play);
		}

		public void ChangeState(State new_state)
		{
			Current_state = new_state;

			// hide all nodes
			foreach (var node in map)
			{
				node.Value.Visible = false;
			}
			// show current
			map[Current_state].Visible = true;
		}
	}


	public partial class UserInterface : CanvasLayer
	{
		// singleton instance
		public static UserInterface Instance { get; private set; }
		// logic node (whatever node is gonna be running process) to pause
		// when user presses pause
		public Node2D Logic { get; set; }
		public Control Hud { get; private set; }
		public Control PauseMenu { get; private set; }
		private StateMachine InterfaceStateMachine;
		public override void _EnterTree()
		{
			Instance = this;
		}

		// Called when the node enters the scene tree for the first time.
		public override void _Ready()
		{
			// change this to whatever is gonna be the logic node
			Logic = new();
			Hud = this.GetNode<Control>("%Hud");
			PauseMenu = this.GetNode<Control>("%PauseMenu");

			InterfaceStateMachine = new(Hud, PauseMenu);
		}

		// Called every frame. 'delta' is the elapsed time since the previous frame.
		public override void _Process(double delta)
		{
			if (Input.IsActionJustPressed("ui_cancel"))
			{
				if (InterfaceStateMachine.Current_state == State.Play)
				{
					Pause();
				}
				else if (InterfaceStateMachine.Current_state == State.Pause)
				{
					Unpause();
				}
			}
			// update UI down here

		}

		public void Pause()
		{
			InterfaceStateMachine.ChangeState(State.Pause);
			Logic.ProcessMode = ProcessModeEnum.Disabled;
		}

		public void Unpause()
		{
			InterfaceStateMachine.ChangeState(State.Play);
			Logic.ProcessMode = ProcessModeEnum.Inherit;
		}
	}
}
