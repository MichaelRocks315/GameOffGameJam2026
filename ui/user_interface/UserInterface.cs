using System;
using Godot;

namespace game.ui.user_interface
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

		public TextureRect HealthBar;

		public int Likes;
		public int Dislikes;
		public int ScoreToWin = 5;
		public int Score;

		private Label WorkingCustomerCount;
		private Label EmptyStationCount;
		private Label CustomerCount;
		private Label FreeEmployeeCount;

		public override void _EnterTree()
		{
			Instance = this;
		}

		// Called when the node enters the scene tree for the first time.
		public override void _Ready()
		{
			Hud = this.GetNode<Control>("%Hud");
			PauseMenu = this.GetNode<Control>("%PauseMenu");


			HealthBar = this.GetNode<TextureRect>("%HealthBar");
			Likes = 0;
			Dislikes = 0;

			WorkingCustomerCount = this.GetNode<Label>("%WorkingCustomerCount");
			EmptyStationCount = this.GetNode<Label>("%EmptyStationCount");
			CustomerCount = this.GetNode<Label>("%CustomerCount");
			FreeEmployeeCount = this.GetNode<Label>("%FreeEmployeeCount");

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
			updateHUD();
		}

		public void Pause()
		{
			InterfaceStateMachine.ChangeState(State.Pause);
			if (Logic != null) Logic.ProcessMode = ProcessModeEnum.Disabled;
		}

		public void Unpause()
		{
			InterfaceStateMachine.ChangeState(State.Play);
			if (Logic != null) Logic.ProcessMode = ProcessModeEnum.Inherit;
		}

		public void updateHUDHealth()
		{
			for(int i = 0; i < HealthBar.GetChildCount()/2; i++)
			{
				TextureRect like = HealthBar.GetNode<TextureRect>("%Like" + i);
				TextureRect dislike = HealthBar.GetNode<TextureRect>("%Dislike" + i);

				if (i < Likes){like.Show();}
				else{like.Hide();}

				if (i < Dislikes){dislike.Show();}
				else{dislike.Hide();}
			}
		}

		public void updateHUDStats()
		{
			
		}
		public void updateHUDStationStats()
		{
			WorkingCustomerCount.Text = (GetTree().GetNodesInGroup("WorkingEmployee").Count).ToString();
			EmptyStationCount.Text = (GetTree().GetNodesInGroup("Workstation").Count).ToString();
			CustomerCount.Text = (GetTree().GetNodesInGroup("Customer").Count).ToString();;
			FreeEmployeeCount.Text = (GetTree().GetNodesInGroup("FreeEmployee").Count).ToString();
		}

		//generic update all elements of HUD b/c im a lazy ass
		public void updateHUD()
		{
			updateHUDHealth();
			updateHUDStats();
			updateHUDStationStats();
		}
	}
}
