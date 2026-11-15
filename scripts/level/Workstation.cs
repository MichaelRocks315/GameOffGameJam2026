using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class Workstation : StaticBody2D
{
	public enum Type
	{
		Test,
		Server,
	}

	[ExportGroup("Workstation")]
	[Export]
	public Type WorkstationType { get; set; } = Type.Test;
	[ExportGroup("Workers")]
	[Export]
	public virtual int MaxWorkers { get; private set; } = 1;
	[Export]
	public virtual float AssignmentTime { get; private set; } = 1f;
	[ExportGroup("Status")]
	[Export]
	public virtual int RateOfLoss { get; private set; } = -10;
	[Export]
	public virtual int RateOfGain { get; private set; } = 10;
	[Export]
	public virtual float FireBurnRate { get; private set; } = 0.02f;


	public WorkstationArea WorkstationArea { get; private set; }
	public Vector2I GridCoordinate { get; private set; }
	public Node2D Pathfinder { get; private set; }
	public Job Job { get; private set; }
	protected TextureProgressBar progressBar;
	protected Timer timer;
	protected GpuParticles2D fire;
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

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();
		AddToGroup(Global.NodeGroup.Workstation.ToString());

		Job = GetNode<Job>("%Job");
		progressBar = GetNode<TextureProgressBar>("TextureProgressBar");
		WorkstationArea = GetNode<WorkstationArea>("%WorkstationArea");
		timer = GetNode<Timer>("Timer");
		fire = GetNode<GpuParticles2D>("FireParticle");
		Pathfinder = GetNode<Node2D>("%Pathfinder");

		timer.Timeout += OnTimerTimeout;
		timer.Start();

		// figure out how to get this stuff better
		GridCoordinate = Global.Instance.Main.PlayableLayer.TileAt(Pathfinder.GlobalPosition);
	}

	public override void _PhysicsProcess(double delta)
	{
		// update timers
		foreach (Candidate candidate in candidates)
		{
			candidate.assignTimer += delta;
		}

		// iterate over a copy for safe removals
		foreach (Candidate candidate in candidates.ToList())
		{
			if (!candidate.character.IsPossessed)
			{
				RemoveFromCandidates(candidate.character);
			}
			else if (candidate.assignTimer >= AssignmentTime && !IsFull())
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

	// maybe protected virtual instead
	private void OnTimerTimeout()
	{
		bool worked = currentWorkers.Any(w => !w.IsPossessed);
		if (worked)
		{
			StationWorked();
		}
		else
		{
			StationIdle();
		}

		fire.AmountRatio = (float)((progressBar.MaxValue / 2 - progressBar.Value) / (progressBar.MaxValue / 2));
	}

	protected virtual void StationWorked()
	{
		progressBar.Value += RateOfGain;
	}

	protected virtual void StationIdle()
	{
		progressBar.Value += RateOfLoss;
	}

	public void AddToStation(Playable character)
	{
		character.Workstation?.RemoveFromStation(character);

		currentWorkers.Add(character);
		RemoveFromCandidates(character);

		character.Workstation = this;

		// type specific code goes here
		switch (WorkstationType)
		{
			case Type.Test:
				character.JobStateMachine = Job.InitTest(character);
				break;
			case Type.Server:
				character.JobStateMachine = Job.Server(character);
				break;
		}
	}

	public void RemoveFromStation(Playable character)
	{
		currentWorkers.Remove(character);
		character.JobStateMachine = null;
		character.NavigationPath.Clear();
	}

	public void AddToCandidates(Playable character)
	{
		if (!IsFull())
		{
			// if not already in, add
			if (!candidates.Exists(x => x.character == character))
			{
				candidates.Add(new Candidate(character));
			}
		}
	}

	public void RemoveFromCandidates(Playable character)
	{
		// should only remove character
		candidates.RemoveAll(x => x.character == character);
	}

	public bool IsEmpty() => currentWorkers.Count == 0;
	public bool IsFull() => currentWorkers.Count >= MaxWorkers;
}
