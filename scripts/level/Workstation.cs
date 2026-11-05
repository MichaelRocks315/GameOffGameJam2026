using Godot;
using System;


public partial class Workstation : StaticBody2D
{

	public const int RATEOFLOSS = -1;
	public const int RATEOFGAIN = 1;

	public string stationName = "burgers";
	//public double health = 50;
	public int change;
	public bool isEmpty = false;
	//public PlayerCharacter2D worker = null;

	private TextureProgressBar progressBar;
	private Area2D workArea;
	private Timer timer;

		public override void _EnterTree()
	{
		GD.Print("Workstation entered tree!");
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		progressBar = GetNode<TextureProgressBar>("TextureProgressBar");
		workArea = GetNode<Area2D>("Area2D");
		timer = GetNode<Timer>("Timer");

		change = RATEOFLOSS;

		//health = (double)progressBar.Value;
		workArea.BodyEntered += OnBodyEntered;
		workArea.BodyExited += OnBodyExited;
		timer.Start();
		timer.Timeout += OnTimerTimeout;
	}

	// // Called every frame. 'delta' is the elapsed time since the previous frame.
	// public override void _Process(double delta)
	// {

	// }

	private void OnTimerTimeout()
	{
		progressBar.Value += change;
		//GD.Print("Progress: " + progressBar.Value);
	}

	private void OnBodyEntered(Node2D body)
	{
	   
		change = RATEOFGAIN;
		GD.Print("entered");
		
	}

	private void OnBodyExited(Node2D body)
	{
	   
		change = RATEOFLOSS;
		GD.Print("exited");
		
	}
}
