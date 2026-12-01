using Godot;
using System;
using System.Globalization;
using System.Threading.Tasks;

public partial class PopupText : Node
{

//made with tutorial https://www.youtube.com/watch?v=F0DQLSiLkjg

//how to use:
//assign a DamageNumbersOrigin node2d to your player
//then when you want the effect to happen do:
//PopupText.DisplayPopup(Text, PopupTextOrigin.GlobalPosition, IsCritical)

private int PopupCount = 0;

public void DisplayPopup(String Text, Vector2 Position, bool IsCritical = false)
	{
		Label Popup = new Label();

		Popup.GlobalPosition = Position;
		Popup.Text = Text.ToString();
		Popup.ZIndex = 5;
		Popup.Theme = GD.Load<Theme>("res://themes/GameOff.tres");
		Popup.Position = Position + new Vector2(0, -(PopupCount * 24));

		PopupCount++;

		LabelSettings Settings = new LabelSettings();

		Color color = Colors.White;

		if (IsCritical){color = new Color("#B22");}
		if (Text == "0"){color = new Color("#FFF8");}

		Settings.FontColor = color;
		Settings.FontSize = 18;
		Settings.OutlineColor = Colors.Black;
		Settings.OutlineSize = 1;

		Popup.LabelSettings = Settings;

		AddChild(Popup);

		ToSignal(Popup, Control.SignalName.Resized);

		Popup.PivotOffset = Popup.Size/2;

		Tween tween = GetTree().CreateTween();
		tween.SetParallel(true);

		// Move upward 24 pixels
		tween.TweenProperty(
			Popup,
			"position:y",
			Popup.Position.Y - 24,
			0.25
		).SetEase(Tween.EaseType.Out);

		// Return to original position
		tween.TweenProperty(
			Popup,
			"position:y",
			Popup.Position.Y,
			0.5
		).SetEase(Tween.EaseType.In).SetDelay(0.25);

		// Shrink away
		tween.TweenProperty(
			Popup,
			"scale",
			Vector2.Zero,
			0.25
		).SetEase(Tween.EaseType.In).SetDelay(2.5);

		// Remove label after animation
		tween.TweenCallback(Callable.From(() =>
		{
			Popup.QueueFree();
			PopupCount--;
		})).SetDelay(3);


	}

}
