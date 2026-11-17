using System;
using System.Collections.Generic;
using Godot;

public partial class EnemyManager : CharacterManager
{
    public List<Spawn> Spawns { get; private set; }

    public EnemyAI Ai = new();
    private PackedScene playableScene = GD.Load<PackedScene>("res://scripts/npc/playable.tscn");

    public override void _Ready()
    {
        // register
        Spawns = Global.FindAllOfType<Spawn>(this);
    }

    public override void _PhysicsProcess(double delta)
    {

    }

    public void SpawnEnemy()
    {
        Playable character = playableScene.Instantiate<Playable>();
        character.CharacterType = Playable.Type.Enemy;
        character.GlobalPosition = Spawns[0].GlobalPosition;
        character.EnemyStateMachine = Ai.Init(character);

        // register
        AddChild(character);
        Characters.Add(character);
    }
}
