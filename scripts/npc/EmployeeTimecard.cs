using System;
using game.ui.user_interface;
using Godot;

public partial class EmployeeTimecard : HBoxContainer
{

	public Label TimerLabel;
	public TextureRect JobIcon;
	private Timer EmployeeTimer;


	public void Init(Playable employee)
	{
		EmployeeTimer = employee.HoursWorked;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		TimerLabel = this.GetNode<Label>("%TimerLabel");
		JobIcon = this.GetNode<TextureRect>("%JobIcon");

		if (UserInterface.Instance.Hud.GetNode<Control>("%EmployeeShifts").GetChildCount() >= 1)
		{
			UserInterface.Instance.Hud.GetNode<Control>("%PanelContainer").Show();
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (!GodotObject.IsInstanceValid(EmployeeTimer))
			return;

		if (EmployeeTimer.IsQueuedForDeletion())
			return;

		TimerLabel.Text = "Off in " + ((int)EmployeeTimer.TimeLeft).ToString();
	}

	public void UpdateJobIcon(Resource icon)
	{
		//GD.Print(icon);
		JobIcon.Texture = icon as Texture2D;
	}

	public void ClockOut()
	{
		if (IsQueuedForDeletion()) return;
		if (UserInterface.Instance.Hud.GetNode<Control>("%EmployeeShifts").GetChildCount() <= 1)
		{
			UserInterface.Instance.Hud.GetNode<Control>("%PanelContainer").Hide();
		}
		QueueFree();
	}

}
