using System;
using System.Collections.Generic;
using Godot;


public partial class Workstation : StaticBody2D
{

<<<<<<< Updated upstream
	public const int RATEOFLOSS = -10;
	public const int RATEOFGAIN = 10;
=======
	public const int RATEOFLOSS = -1;
	public const int RATEOFGAIN = 1;
	public const float FIREBURNRATE = 0.02f;
>>>>>>> Stashed changes

	public string stationName = "burgers";
	//public double health = 50;
	public int change;
	public bool isEmpty = false;
	public int MaxWorkers { get; private set; } = 2;
	//public PlayerCharacter2D worker = null;

	private TextureProgressBar progressBar;
	private Area2D workArea;
	private Timer timer;
	private GpuParticles2D fire;

	private readonly List<Playable> currentWorkers = [];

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
		fire = GetNode<GpuParticles2D>("FireParticle");

		change = RATEOFLOSS;

		//health = (double)progressBar.Value;
		workArea.AreaEntered += OnAreaEntered;
		workArea.AreaExited += OnAreaExited;
		timer.Start();
		timer.Timeout += OnTimerTimeout;
	}

	// // Called every frame. 'delta' is the elapsed time since the previous frame.
	// public override void _Process(double delta)
	// {

	// }

	private void OnTimerTimeout()
	{
		if (currentWorkers.Count == 0)
		{
			progressBar.Value += RATEOFLOSS;
		}
		else
		{
			progressBar.Value += RATEOFGAIN;
		}
		//GD.Print("Progress: " + progressBar.Value);
		fire.AmountRatio = (float)((progressBar.MaxValue/2 - progressBar.Value) / (progressBar.MaxValue/2));
	}

	private void OnAreaEntered(Area2D area)
	{
<<<<<<< Updated upstream
		// currently set to possessionarea can change later if a different hitbox is needed
		if (area is PossessionArea a && a.Owner is Playable character)
		{
			if (currentWorkers.Count < MaxWorkers)
			{
				GD.Print("Adding to Workstation");
				if (!currentWorkers.Contains(character)) currentWorkers.Add(character);
			}
			else
			{
				GD.Print("Workstation is full");
			}
		}
=======
	   
		change = RATEOFGAIN;
		//GD.Print("entered");
		
>>>>>>> Stashed changes
	}

	private void OnAreaExited(Area2D area)
	{
<<<<<<< Updated upstream
		if (area is PossessionArea a && a.Owner is Playable character)
		{
			if (currentWorkers.Contains(character))
			{
				currentWorkers.Remove(character);
				GD.Print("Removing from Workstation");
			}
		}
=======
	   
		change = RATEOFLOSS;
		//GD.Print("exited");
		
>>>>>>> Stashed changes
	}
}
