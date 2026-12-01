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
		Burger,
		Fries,
		Dishes,
		Janitor,
		FoodPrep,
		Condiments,
		Breakroom,
		Register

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
	public virtual float WorkValue { get; private set; } = 100.00f;
	public virtual int TimesCompleted { get; set; } = 0;

	public WorkstationManager StationManager => Global.Instance.Main.WorkstationManager;

	public int Dishes => Global.Instance.Main.WorkstationManager.Dishes;
	public int Inventory => Global.Instance.Main.WorkstationManager.Inventory;

	public int Potatoes => Global.Instance.Main.WorkstationManager.Potatoes;
	public int Beef => Global.Instance.Main.WorkstationManager.Beef;

	public bool needsDishes = false;
	public bool needsInventory = false;

	public bool needsPotatoes = false;
	public bool needsBeef = false;

	public WorkstationArea WorkstationArea { get; private set; }
	public Vector2I GridCoordinate { get; private set; }
	public Node2D Pathfinder { get; private set; }
	public EmployeeAI EmployeeAI { get; private set; }
	protected TextureProgressBar IdleProgressBar;
	protected TextureProgressBar WorkDoneProgressBar;
	protected Timer Timer;
	protected GpuParticles2D Fire;

	public Resource JobIcon;
	public Sprite2D Circle;
	protected AtlasTexture RedCircle;
	protected AtlasTexture GreenCircle;
	public Sprite2D ResourceVisual;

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

		EmployeeAI = GetNode<EmployeeAI>("%EmployeeAI");
		IdleProgressBar = GetNode<TextureProgressBar>("%IdleProgressBar");
		WorkDoneProgressBar = GetNode<TextureProgressBar>("%WorkDoneProgressBar");
		WorkDoneProgressBar.MaxValue = WorkValue;
		WorkstationArea = GetNode<WorkstationArea>("%WorkstationArea");
		Timer = GetNode<Timer>("Timer");
		Fire = GetNode<GpuParticles2D>("FireParticle");

		Circle = GetNode<Sprite2D>("%Circle");
		RedCircle = GD.Load<AtlasTexture>("res://resources/red_circle.tres");
		GreenCircle = GD.Load<AtlasTexture>("res://resources/green_circle.tres");
		Circle.Texture = GreenCircle;
		Circle.Hide();


		Pathfinder = GetNode<Node2D>("%Pathfinder");

		Timer.Timeout += OnTimerTimeout;
		Timer.Start();

		// type specific code goes here
		switch (WorkstationType)
		{
			case Type.Burger:
				WorkValue = 50.00f;
				WorkDoneProgressBar.MaxValue = WorkValue;
				needsDishes = true;
				needsInventory = true;
				needsBeef = true;
				JobIcon = GD.Load<AtlasTexture>("res://resources/burger.tres");
				break;
			case Type.Fries:
				WorkValue = 40.00f;
				WorkDoneProgressBar.MaxValue = WorkValue;
				needsDishes = false;
				needsInventory = true;
				needsPotatoes = true;
				JobIcon = GD.Load<AtlasTexture>("res://resources/fries.tres");
				break;
			case Type.Dishes:
				WorkValue = 20.00f;
				WorkDoneProgressBar.MaxValue = WorkValue;
				JobIcon = GD.Load<AtlasTexture>("res://resources/sink.tres");
				ResourceVisual = GetNode<Sprite2D>("%ResourceVisual");
				ResourceVisual.Texture = GD.Load<AtlasTexture>("res://resources/dirty_dishes.tres");
				ResourceVisual.Show();
				break;
			case Type.Janitor:
				IdleProgressBar.Visible = false;
				WorkDoneProgressBar.Visible = false;
				JobIcon = GD.Load<AtlasTexture>("res://resources/broom.tres");
				break;
			case Type.Condiments:
				WorkValue = 10.00f;
				IdleProgressBar.Visible = false;
				WorkDoneProgressBar.Visible = false;
				JobIcon = GD.Load<AtlasTexture>("res://resources/mustard.tres");
				break;
			case Type.Breakroom:
				WorkValue = 10000.00f;
				IdleProgressBar.Visible = false;
				WorkDoneProgressBar.Visible = false;
				GetNode<CollisionShape2D>("CollisionShape2D").Disabled = true;
				Fire.Emitting = false;
				JobIcon = GD.Load<AtlasTexture>("res://resources/question.tres");
				break;
			case Type.Server:
				JobIcon = GD.Load<AtlasTexture>("res://resources/plate.tres");
				WorkDoneProgressBar.Visible = false;
				IdleProgressBar.Visible = false;
				Fire.Emitting = false;
				break;
			case Type.FoodPrep:
				WorkValue = 32.00f;
				JobIcon = GD.Load<AtlasTexture>("res://resources/knife.tres");
				WorkDoneProgressBar.MaxValue = WorkValue;
				IdleProgressBar.Visible = false;
				break;
			case Type.Register:
				JobIcon = GD.Load<AtlasTexture>("res://resources/register.tres");
				IdleProgressBar.Visible = false;
				Fire.Emitting = false;
				WorkDoneProgressBar.Visible = false;
				break;
		}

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

	protected virtual void OnTimerTimeout()
	{
		if (WorkstationType == Type.Janitor || WorkstationType == Type.Condiments) return;

		bool worked = currentWorkers.Any(w => !w.IsPossessed);

		if (needsDishes && Dishes <= 0)
		{
			//GD.Print("No Dishes");

			return;
		}

		if (needsPotatoes && Potatoes <= 0)
		{
			//GD.Print("No Potatoes");

			return;
		}
		if (WorkstationType == Type.Fries && StationManager.Fries == StationManager.MaxFries)
		{
			//GD.Print("Maximum Fries");
			return;
		}


		if (needsBeef && Beef <= 0)
		{
			//GD.Print("No Beef");

			return;
		}
		if (WorkstationType == Type.Burger && StationManager.Burgers == StationManager.MaxBurgers)
		{
			//GD.Print("Maximum Burgers");
			return;
		}
		
		// if (needsInventory && Inventory <= 0)
		// {
		// 	GD.Print("No Inventory Space");
		// 	return;
		// }

		if (WorkstationType == Type.Dishes && Dishes == Global.Instance.Main.WorkstationManager.MaxDishes)
		{
			//cannot complete dishes if max dishes is reached
			ResourceVisual.Hide();
			return;
		}

		// if (WorkstationType == Type.FoodPrep && Potatoes == Global.Instance.Main.WorkstationManager.MaxPotatoes)
		// {

		// 	return;
		// }

		if (worked)
		{
			StationWorked();
		}
		else
		{
			StationIdle();
		}

		if (WorkstationType != Type.Breakroom)
		{
			Fire.AmountRatio = (float)((IdleProgressBar.MaxValue / 2 - IdleProgressBar.Value) / (IdleProgressBar.MaxValue / 2));
		}
	}

	protected virtual void StationWorked()
	{

		float WorkDone = currentWorkers.Sum(worker => worker.WorkRate);
		WorkDoneProgressBar.Value += WorkDone;

		//GD.Print(WorkDoneProgressBar.Value);
		if (WorkDoneProgressBar.Value >= WorkValue)
		{
			CompletedCycle();
			Global.Instance.Main.WorkstationManager.IncrementWorkstationScore(this);
		}

		//lowkey this is obsolete but I might want it later
		IdleProgressBar.Value += RateOfGain;
	}

	protected virtual void CompletedCycle()
	{
		WorkDoneProgressBar.Value = WorkDoneProgressBar.MinValue;
		TimesCompleted++;
	}

	protected virtual void StationIdle()
	{
		IdleProgressBar.Value += RateOfLoss;
	}

	public void AddToStation(Playable character)
	{
		character.Workstation?.RemoveFromStation(character);

		currentWorkers.Add(character);
		RemoveFromCandidates(character);

		character.Workstation = this;

		//update groups
		character.AddToGroup(Global.NodeGroup.WorkingEmployee.ToString());
		character.RemoveFromGroup(Global.NodeGroup.FreeEmployee.ToString());
		//visuals
		Circle.Texture = RedCircle;
		character.UpdateJob(JobIcon);

		// type specific code goes here
		switch (WorkstationType)
		{
			case Type.Test:
				character.JobStateMachine = EmployeeAI.InitTest(character);
				break;
			case Type.Server:
				character.JobStateMachine = EmployeeAI.Server(character);
				break;
			case Type.Burger:
				character.JobStateMachine = EmployeeAI.InitTest(character);
				break;
			case Type.Fries:
				character.JobStateMachine = EmployeeAI.InitTest(character);
				break;
			case Type.Janitor:
				character.JobStateMachine = EmployeeAI.Janitor(character);
				break;
			case Type.Condiments:
				character.JobStateMachine = EmployeeAI.Condiments(character);
				break;
			case Type.Dishes:
				character.JobStateMachine = EmployeeAI.InitTest(character);
				break;
			case Type.FoodPrep:
				character.JobStateMachine = EmployeeAI.InitTest(character);
				break;
			case Type.Register:
				character.JobStateMachine = EmployeeAI.InitTest(character);
				break;
			case Type.Breakroom:
				character.JobStateMachine = EmployeeAI.InitTest(character);
				break;
			
		}
	}

	public void RemoveFromStation(Playable character)
	{
		currentWorkers.Remove(character);
		character.JobStateMachine = null;
		character.NavigationPath.Clear();

		//update groups
		character.AddToGroup(Global.NodeGroup.FreeEmployee.ToString());
		character.RemoveFromGroup(Global.NodeGroup.WorkingEmployee.ToString());

		//visuals
		Circle.Texture = GreenCircle;
		character.UpdateJob(GD.Load<AtlasTexture>("res://resources/question.tres"));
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
