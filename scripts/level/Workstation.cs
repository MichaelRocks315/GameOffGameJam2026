using System;
using System.Collections.Generic;
using Godot;

public partial class Workstation : StaticBody2D
{
	public enum Type
	{
		Burgers,
		Fries
	}
	[Export]
	public Type WorkstationType = Type.Burgers;
	[ExportGroup("Settings")]
	[Export]
	public int RateOfLoss { get; private set; } = -10;
	[Export]
	public int RateOfGain { get; private set; } = 10;
	[Export]
	public float FireBurnRate { get; private set; } = 0.02f;
	[Export]
	public int MaxWorkers { get; private set; } = 1;

	private TextureProgressBar progressBar;
	private Area2D workArea;
	private Timer timer;
	private GpuParticles2D fire;

	private readonly List<Playable> currentWorkers = [];

	public override void _EnterTree()
	{
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		progressBar = GetNode<TextureProgressBar>("TextureProgressBar");
		workArea = GetNode<Area2D>("Area2D");
		timer = GetNode<Timer>("Timer");
		fire = GetNode<GpuParticles2D>("FireParticle");

		workArea.AreaEntered += OnAreaEntered;
		workArea.AreaExited += OnAreaExited;
		timer.Start();
		timer.Timeout += OnTimerTimeout;
	}

	private void OnTimerTimeout()
	{
		if (IsEmpty())
		{
			progressBar.Value += RateOfLoss;
		}
		else
		{
			progressBar.Value += RateOfGain;
		}

		fire.AmountRatio = (float)((progressBar.MaxValue / 2 - progressBar.Value) / (progressBar.MaxValue / 2));
	}

	private void OnAreaEntered(Area2D area)
	{
		// currently set to possessionarea can change later if a different hitbox is needed
		if (area is PossessionArea a && a.Owner is Playable character)
		{
			if (currentWorkers.Count < MaxWorkers)
			{
				//GD.Print("Adding to Workstation");
				if (!currentWorkers.Contains(character)) currentWorkers.Add(character);
			}
			else
			{
				//GD.Print("Workstation is full");
			}
		}
	}

	private void OnAreaExited(Area2D area)
	{
		if (area is PossessionArea a && a.Owner is Playable character)
		{
			if (currentWorkers.Contains(character))
			{
				currentWorkers.Remove(character);
				//GD.Print("Removing from Workstation");
			}
		}
	}

	private bool IsEmpty() => currentWorkers.Count == 0;
}
