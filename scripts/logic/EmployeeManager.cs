using System;
using System.Collections.Generic;
using Godot;

public partial class EmployeeManager : Node
{
    public List<Spawn> Spawns { get; private set; }
    public List<Workstation> Stations { get; private set; }
    public List<Playable> Employees { get; private set; } = [];

    private PackedScene playableScene = GD.Load<PackedScene>("res://scripts/npc/playable.tscn");

    public override void _Ready()
    {
        // register
        Spawns = Global.FindAllOfType<Spawn>(this);
        Stations = Global.FindAllOfType<Workstation>(this);
    }

    public void SpawnEmployee()
    {
        Playable character = playableScene.Instantiate<Playable>();
        character.CharacterType = Playable.Type.Goblin;
        AddChild(character);

        character.GlobalPosition = Spawns[0].GlobalPosition;

        Workstation station = Stations[0];
        character.Workstation = station;
        character.GetJob(station.Job);

        Employees.Add(character);
        station.AddToStation(character);
    }
}
