using Godot;
using System;

public partial class WinScreen : Node2D
{
	public void Init(bool playerWon)
	{
		if (playerWon)
			GetNode<Control>("%WinText").Show();
		else
			GetNode<Control>("%LoseText").Show();
	}
}
