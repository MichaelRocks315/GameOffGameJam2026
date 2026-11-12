using System;
using System.Collections.Generic;
using Godot;

public partial class CustomerManager : Node
{
    public List<Spawn> Spawns { get; private set; }
    public List<CustomerStation> Stations { get; private set; }
    public List<Playable> Customers { get; private set; } = [];

    private PackedScene playableScene = GD.Load<PackedScene>("res://scripts/npc/playable.tscn");

    public override void _Ready()
    {
        // register
        Spawns = Global.FindAllOfType<Spawn>(this);
        Stations = Global.FindAllOfType<CustomerStation>(this);
    }

    // doesn't respect customer station list rn
    public void SpawnCustomer()
    {
        Playable character = playableScene.Instantiate<Playable>();
        character.CharacterType = Playable.Type.Customer;
        AddChild(character);

        character.GlobalPosition = Spawns[0].GlobalPosition;

        CustomerStation station = Stations[0];
        character.CustomerStation = station;
        character.GetCustomerAI(station.Ai);

        Customers.Add(character);
        station.AddCustomer(character);
    }
}
