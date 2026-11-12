using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class SeatsManager : Node2D
{
    public CustomerStation Station { get; private set; }
    // add Sprite2D's as a child for seat positions

    public class Seat(Playable c, Sprite2D n)
    {
        public Playable character = c;
        public Sprite2D node = n;
    }
    public List<Seat> Seats { get; private set; } = [];

    public override void _Ready()
    {
        Station = GetParent<CustomerStation>();

        // register
        var nodes = Global.FindAllOfType<Sprite2D>(this);
        foreach (Sprite2D node in nodes)
        {
            node.Visible = false;
            Seats.Add(new(null, node));
        }
    }

    public bool IsEmpty() => Seats.All(s => s.character is null);
    public bool IsFull() => Seats.All(s => s.character is not null);
    public bool AddToSeat(Playable character)
    {
        if (!IsFull())
        {
            foreach (Seat seat in Seats)
            {
                if (seat.character is null)
                {
                    seat.character = character;
                    character.GlobalPosition = seat.node.GlobalPosition;
                    // make sprite face towards station
                    character.UpdateVisuals = false;
                    character.Sprite.Stop();
                    character.Sprite.FlipH = Station.GlobalPosition.X < character.GlobalPosition.X;
                    return true;
                }
            }
        }
        return false;
    }
}
