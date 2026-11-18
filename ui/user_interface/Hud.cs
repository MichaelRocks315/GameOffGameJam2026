using System;
using Godot;

public partial class Hud : Control
{
	public Label WorkingCustomerCount;
	public Label EmptyStationCount;
	public Label CustomerCount;
	public Label FreeEmployeeCount;

	public TextureRect HealthBar;

	public int Likes;
	public int Dislikes;
	public int ScoreToWin = 5;
	public int Score;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		WorkingCustomerCount = this.GetNode<Label>("%WorkingCustomerCount");
		EmptyStationCount = this.GetNode<Label>("%EmptyStationCount");
		CustomerCount = this.GetNode<Label>("%CustomerCount");
		FreeEmployeeCount = this.GetNode<Label>("%FreeEmployeeCount");

		HealthBar = this.GetNode<TextureRect>("%HealthBar");
		Likes = 0;
		Dislikes = 0;
	}

	public void updateHUDHealth()
	{
		for (int i = 0; i < HealthBar.GetChildCount() / 2; i++)
		{
			TextureRect like = HealthBar.GetNode<TextureRect>("%Like" + i);
			TextureRect dislike = HealthBar.GetNode<TextureRect>("%Dislike" + i);

			if (i < Likes) { like.Show(); }
			else { like.Hide(); }

			if (i < Dislikes) { dislike.Show(); }
			else { dislike.Hide(); }
		}
	}

	public void updateHUDStats()
	{

	}
	public void updateHUDStationStats()
	{
		WorkingCustomerCount.Text = (GetTree().GetNodesInGroup("WorkingEmployee").Count).ToString();
		EmptyStationCount.Text = (GetTree().GetNodesInGroup("Workstation").Count).ToString();
		CustomerCount.Text = (GetTree().GetNodesInGroup("Customer").Count).ToString(); ;
		FreeEmployeeCount.Text = (GetTree().GetNodesInGroup("FreeEmployee").Count).ToString();
	}

	//generic update all elements of HUD b/c im a lazy ass
	public void updateHUD()
	{
		updateHUDHealth();
		updateHUDStats();
		updateHUDStationStats();
	}
}
