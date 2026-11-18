using System;
using Godot;

public partial class AttackSwipe : Node2D
{
    [Export]
    public float ArcAngle = 2.3f;
    [Export]
    public double Duration = 0.15;
    [Export]
    public float Radius = 16f;
    [Export]
    public float Width = 10f;


    private float progress;

    public static void Spawn(Node parent, Vector2 position, Vector2 direction)
    {
        AttackSwipe swipe = new();
        parent.AddChild(swipe);
        swipe.GlobalPosition = position;
        swipe.Rotation = direction.Angle();
    }

    public override void _Ready()
    {
        Tween tween = CreateTween();
        tween.TweenMethod(Callable.From<float>(SetProgress), 0f, 1f, Duration);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    private void SetProgress(float prog)
    {
        progress = prog;
        QueueRedraw();
    }

    public override void _Draw()
    {
        float start = -ArcAngle / 2f;
        float head = start + ArcAngle * Mathf.Min(progress * 1.5f, 1f);
        float tail = start + ArcAngle * Mathf.Max(progress * 1.5f - 0.5f, 0f);

        if (head <= tail) return;

        var color = new Color(1, 1, 1, 1f - progress);
        DrawArc(Vector2.Zero, Radius, tail, head, 12, color, Width);
    }
}
