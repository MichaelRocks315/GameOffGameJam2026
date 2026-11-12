using System;
using System.Collections.Generic;
using Godot;

public partial class CustomerManager : Node
{
    public List<CustomerSpawn> Spawns { get; private set; }
    public List<CustomerStation> Stations { get; private set; }

    private PackedScene playableScene = GD.Load<PackedScene>("res://scripts/npc/playable.tscn");

    public override void _Ready()
    {
        // register spawnpoints and station
        Spawns = Global.FindAllOfType<CustomerSpawn>(this);
        Stations = Global.FindAllOfType<CustomerStation>(this);
    }

    public void SpawnCustomer()
    {
        Playable character = playableScene.Instantiate<Playable>();
        character.CharacterType = Playable.Type.Customer;
        AddChild(character);

        character.GlobalPosition = Spawns[0].GlobalPosition;

        CustomerStation station = Stations[0];
        character.CustomerStation = station;
        character.GetCustomerAI(station.Ai);
    }
}
