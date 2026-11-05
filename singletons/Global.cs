using System;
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

	public override void _EnterTree()
	{
		Instance = this;
	}

	public override void _Ready()
	{
	}



	public override void _Process(double delta)
	{
	}
}