using System;
using Arch.Core;
using Arch.Core.Extensions;
using Godot;

public partial class Global : Node
{
	/*
	global singleton autoloaded at game startup
	*/

	public enum UserControls
	{
		MoveUp,
		MoveDown,
		MoveLeft,
		MoveRight,
		Possess,
	}
	public static Global Instance { get; private set; }
	public World World { get; private set; }

	public override void _EnterTree()
	{
		Instance = this;
	}

	public override void _Ready()
	{
		LoadWorld();
	}

	public void LoadWorld()
	{
		DestroyWorld();
		World = World.Create();
	}

	public void DestroyWorld()
	{
		if (World != null)
		{
			World.Destroy(World);
			World = null;
		}
	}

	public override void _Process(double delta)
	{
		if (World == null) return;
	}
}