using game.ui.user_interface;
using Godot;

public partial class ThanksForPlaying: Control
{
	public override void _Ready()
	{
		UserInterface.Instance.Hide();
		GetNode<Control>("%ThankYouForPlaying").Modulate = new Color(1, 1, 1, 0);
		GetNode<Control>("%Title").Modulate = new Color(1, 1, 1, 0);
		GetNode<Control>("%AGameByText").Modulate = new Color(1, 1, 1, 0);
		GetNode<Control>("%BagelBox").Modulate = new Color(1, 1, 1, 0);
	}

	public override void _Process(double delta)
	{
		var thankYou = GetNode<Control>("%ThankYouForPlaying");
		var title = GetNode<Control>("%Title");
		var gameBy = GetNode<Control>("%AGameByText");
		var image = GetNode<Control>("%BagelBox");

		if (GetNode<Timer>("%TYFPTimer").IsStopped() && thankYou.Modulate.A < 1)
			thankYou.Modulate = new Color(1, 1, 1, Mathf.Min(thankYou.Modulate.A + 0.001f, 1));

		if (GetNode<Timer>("%TitleTimer").IsStopped() && title.Modulate.A < 1)
			title.Modulate = new Color(1, 1, 1, Mathf.Min(title.Modulate.A + 0.001f, 1));

		if (GetNode<Timer>("%GameByTimer").IsStopped() && gameBy.Modulate.A < 1)
			gameBy.Modulate = new Color(1, 1, 1, Mathf.Min(gameBy.Modulate.A + 0.001f, 1));

		if (GetNode<Timer>("%ImageTimer").IsStopped() && image.Modulate.A < 1)
			image.Modulate = new Color(1, 1, 1, Mathf.Min(image.Modulate.A + 0.001f, 1));
	}
}
