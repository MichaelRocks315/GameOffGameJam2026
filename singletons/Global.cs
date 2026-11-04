using System;
using Godot;

public partial class Global : Node
{
	/*
    global singleton autoloaded at game startup
    */

	// singleton instance
	public static Global Instance { get; private set; }
	public override void _EnterTree()
	{
		Instance = this;
	}
}