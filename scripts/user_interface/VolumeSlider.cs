using Godot;
using System;

public partial class VolumeSlider : HSlider
{
	[Export]
	private String BusName;
	private int BusIndex;

	private Label ValueLabel;
	 

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BusIndex = AudioServer.GetBusIndex(BusName);
		ValueChanged += OnValueChanged;
		ValueLabel = GetNode<Label>("%ValueNumber");

		Value = Mathf.DbToLinear(AudioServer.GetBusVolumeDb(BusIndex));
		ValueLabel.Text = Value.ToString();
	}

	public void OnValueChanged(double val)
	{
		AudioServer.SetBusVolumeDb(BusIndex, Mathf.LinearToDb((float)val));
		ValueLabel.Text = val.ToString();
	}
}
