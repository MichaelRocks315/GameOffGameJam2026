using System;
using System.ComponentModel.DataAnnotations;
using Godot;

public partial class Hud : Control
{
	public Label WorkingCustomerCount;
	public Label EmptyStationCount;
	public Label CustomerCount;
	public Label FreeEmployeeCount;

	public TextureRect HealthBar;

	public Label InventoryCountLabel;
	public RichTextLabel BurgerCountLabel;
	public RichTextLabel DishesCountLabel;
	public RichTextLabel FriesCountLabel;
	public RichTextLabel OrderCountLabel;
	public RichTextLabel PotatoCountLabel;
	public RichTextLabel BeefCountLabel;
	public RichTextLabel TrashCountLabel;

	private WorkstationManager StationManager => Global.Instance.Main.WorkstationManager;

	public int Dislikes
		{
			get => StationManager.Dislikes;
			set => StationManager.Dislikes = value;
		}

	public int Likes
		{
			get => StationManager.Likes;
			set => StationManager.Likes = value;
		}

	public int ScoreToWin => StationManager.ScoreToWin;
	public int Dishes => StationManager.Dishes;
	public int Inventory => StationManager.Inventory;
	public int Burgers => StationManager.Burgers;
	public int Fries => StationManager.Fries;
	public int Orders => StationManager.Orders;
	public int Potatoes => StationManager.Potatoes;
	public int Beef => StationManager.Beef;
	public int Trash => StationManager.Trash;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		WorkingCustomerCount = this.GetNode<Label>("%WorkingCustomerCount");
		EmptyStationCount = this.GetNode<Label>("%EmptyStationCount");
		CustomerCount = this.GetNode<Label>("%CustomerCount");
		FreeEmployeeCount = this.GetNode<Label>("%FreeEmployeeCount");

		InventoryCountLabel = this.GetNode<Label>("%InventoryCount");
		BurgerCountLabel = this.GetNode<RichTextLabel>("%BurgerCount");
		DishesCountLabel = this.GetNode<RichTextLabel>("%DishesCount");
		FriesCountLabel = this.GetNode<RichTextLabel>("%FriesCount");
		OrderCountLabel = this.GetNode<RichTextLabel>("%OrderCount");
		BeefCountLabel = this.GetNode<RichTextLabel>("%BeefCount");
		PotatoCountLabel = this.GetNode<RichTextLabel>("%PotatoCount");
		TrashCountLabel = this.GetNode<RichTextLabel>("%TrashCount");

		HealthBar = this.GetNode<TextureRect>("%HealthBar");
		// Hide();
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
		InventoryCountLabel.Text = Inventory.ToString();
		coloredLabel(Dishes, StationManager.MaxDishes, DishesCountLabel);
		coloredLabel(Burgers, StationManager.MaxBurgers, BurgerCountLabel);
		coloredLabel(Fries, StationManager.MaxFries, FriesCountLabel);
		coloredLabel(Orders, StationManager.MaxOrders, OrderCountLabel);
		PotatoCountLabel.Text = Potatoes.ToString();
		BeefCountLabel.Text = Beef.ToString();
	}

	public void coloredLabel(int Count, int MaxCount, RichTextLabel HUDLabel)
	{
		if (Count >= MaxCount)
		{
			HUDLabel.Text = "[color=green]" + Count.ToString() + "[/color]";
		}
		else if (Count <= 0){
			HUDLabel.Text = "[color=red]" + Count.ToString() + "[/color]";
		}
		else {
			HUDLabel.Text = Count.ToString();
		}
	}

	public void updateHUDStationStats()
	{
		WorkingCustomerCount.Text = (GetTree().GetNodesInGroup("WorkingEmployee").Count).ToString();
		EmptyStationCount.Text = (GetTree().GetNodesInGroup("Workstation").Count).ToString();
		CustomerCount.Text = (GetTree().GetNodesInGroup("Customer").Count).ToString(); ;
		FreeEmployeeCount.Text = (GetTree().GetNodesInGroup("FreeEmployee").Count).ToString();
		TrashCountLabel.Text = Trash.ToString();
	}

	//generic update all elements of HUD b/c im a lazy ass
	public void updateHUD()
	{
		 if (Global.Instance?.Main?.WorkstationManager == null)
			return;
		updateHUDHealth();
		updateHUDStats();
		updateHUDStationStats();
	}
}
