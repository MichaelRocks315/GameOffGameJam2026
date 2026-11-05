using System;
using System.Collections.Generic;
using Godot;

public enum Team
{
    Player,
    Hostile,
    Neutral
}
public record struct NodeRef { public Node Node; }
public record struct Behavior
{
    public Team Team;
    public Behavior() { }
}
public record struct Health { public int Value; }