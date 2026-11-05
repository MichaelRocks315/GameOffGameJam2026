using System;
using System.Collections.Generic;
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
	public Player Player { get; private set; }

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

	public void AttachPlayer(Player p)
	{
		Player = p;
	}

	public static List<T> FindAllOfType<T>(Node root) where T : class
	{
		List<T> results = [];
		foreach (Node child in root.GetChildren())
		{
			if (child is T match)
				results.Add(match);
			results.AddRange(FindAllOfType<T>(child) ?? []);
		}
		return results ?? [];
	}
}