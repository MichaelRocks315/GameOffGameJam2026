using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class CustomerManager : Node
{
    public List<Spawn> Spawns { get; private set; }
    public List<CustomerStation> Stations { get; private set; }
    public List<Playable> Customers { get; private set; } = [];
    public Queue<Playable> Orders { get; private set; } = [];

    private PackedScene playableScene = GD.Load<PackedScene>("res://scripts/npc/playable.tscn");

    public override void _Ready()
    {
        // register
        Spawns = Global.FindAllOfType<Spawn>(this);
        Stations = Global.FindAllOfType<CustomerStation>(this);
    }

    public override void _PhysicsProcess(double delta)
    {
        // assign waiting customers to an open station
        var openStations = Stations.Where(s => !s.IsFull()).ToList();
        foreach (Playable character in Customers)
        {
            if (openStations.Count == 0) break;

            if (character.CustomerStation is null)
            {
                CustomerStation station = openStations[GD.RandRange(0, openStations.Count - 1)];
                station.AddCustomer(character);

                if (station.IsFull()) openStations.Remove(station);
            }
        }
    }

    public void SpawnCustomer()
    {
        Playable character = playableScene.Instantiate<Playable>();
        character.CharacterType = Playable.Type.Customer;
        character.GlobalPosition = Spawns[0].GlobalPosition;

        // register
        AddChild(character);
        Customers.Add(character);
    }
}
