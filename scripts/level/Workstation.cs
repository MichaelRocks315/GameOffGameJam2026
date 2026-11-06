using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class Workstation : StaticBody2D
{
	public enum Type
	{
		None,
		Burgers,
		Fries
	}
	[Export]
	public Type WorkstationType = Type.Burgers;
	[ExportGroup("WorkStation Settings")]
	[Export]
	public int RateOfLoss { get; private set; } = -10;
	[Export]
	public int RateOfGain { get; private set; } = 10;
	[Export]
	public int MaxWorkers { get; private set; } = 1;
	[ExportGroup("Possession Settings")]
	[Export]
	public float AssignmentTime = 1f;

	public WorkstationArea WorkstationArea { get; private set; }

	public Vector2I GridCoordinate { get; private set; }

	private TextureProgressBar progressBar;
	private Timer timer;
	private GpuParticles2D fire;
	private class Candidate(Playable character)
	{
		public Playable character = character;
		public double assignTimer = 0f;
	}
	private readonly List<Candidate> candidates = [];
	public readonly List<Playable> currentWorkers = [];

	public override void _EnterTree()
	{
	}

	public void Init(int number, Vector2 coordinate, Vector2 pos)
	{
		WorkstationType = (Type)number;
		// tile below cause the workstation tile isn't playable
		GridCoordinate = (Vector2I)coordinate + Vector2I.Down;
		GlobalPosition = pos;

		switch (WorkstationType)
		{
			case Type.Burgers:
				break;

			case Type.Fries:
				RateOfLoss = -5;
				RateOfGain = 5;
				break;
		}
		GD.Print(GridCoordinate);
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();

		progressBar = GetNode<TextureProgressBar>("TextureProgressBar");
		WorkstationArea = GetNode<WorkstationArea>("%WorkstationArea");
		timer = GetNode<Timer>("Timer");
		fire = GetNode<GpuParticles2D>("FireParticle");

		timer.Start();
		timer.Timeout += OnTimerTimeout;
	}

	public override void _PhysicsProcess(double delta)
	{
		// update timers
		for (int i = 0; i < candidates.Count; i++)
		{
			var c = candidates[i];
			c.assignTimer += (float)delta;
			candidates[i] = c;
		}

		// iterate over a copy for safe removals
		foreach (Candidate candidate in candidates.ToList())
		{
			if (candidate.assignTimer >= AssignmentTime && !IsFull())
			{
				AddToStation(candidate.character);
			}
		}

		// remove all candidates when the station is full
		if (IsFull())
		{
			candidates.Clear();
		}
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



	public void AddToStation(Playable character)
	{
		GD.Print("Adding to Workstation");
		currentWorkers.Add(character);
		RemoveFromCandidates(character);

		character.Workstation = this;
		character.PathfindWorkstation();
	}

	public void RemoveFromStation(Playable character)
	{
		currentWorkers.Remove(character);
	}

	public void AddToCandidates(Playable character)
	{
		if (!IsFull())
		{
			// if not already in, add
			if (!candidates.Exists(x => x.character == character))
			{
				GD.Print("Adding Candidate");
				candidates.Add(new Candidate(character));
			}
		}
		else
		{
			GD.Print("Workstation is full");
		}
	}

	public void RemoveFromCandidates(Playable character)
	{
		// should only remove character
		candidates.RemoveAll(x => x.character == character);
	}

	public bool IsEmpty() => currentWorkers.Count == 0;
	public bool IsFull() => currentWorkers.Count == MaxWorkers;
}
