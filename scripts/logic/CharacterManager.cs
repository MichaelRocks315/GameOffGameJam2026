using System;
using System.Collections.Generic;
using Godot;

public partial class CharacterManager : Node
{
    public List<Playable> Characters { get; } = [];

    public override void _Ready()
    {
        ChildEnteredTree += child => { if (child is Playable p) Characters.Add(p); };
        ChildExitingTree += child => { if (child is Playable p) Characters.Remove(p); };
    }
}