using System;
using System.Collections.Generic;
using Godot;

public partial class Global : Node
{
	/*
	global singleton autoloaded at game startup
	*/
	public static Global Instance { get; private set; }

	public enum UserControls
	{
		MoveUp,
		MoveDown,
		MoveLeft,
		MoveRight,
		Possess,
		Attack
	}

	public enum NodeGroup
	{
		Playable,
		Workstation,
		CustomerStation,
		CustomerSpawn,
	}

	public static readonly Vector2I TILE_SIZE = new(16, 16);


	public Main Main { get; private set; }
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

	public void AttachMain(Main m)
	{
		Main = m;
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

	public static void UpdateSpriteOnVelocity(AnimatedSprite2D Sprite, Vector2 Velocity, float speed)
	{
		// visuals
		// don't swap when between 5% of speed
		float swap = speed * .05f;
		if (Velocity.X < swap)
		{
			Sprite.FlipH = true;
		}
		else if (Velocity.X > swap)
		{
			Sprite.FlipH = false;
		}
	}
}