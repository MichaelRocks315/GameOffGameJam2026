using System;
using System.Collections.Generic;
using System.Linq;
using game.scripts.logic;
using Godot;

public abstract class EnemyState(Playable character) : State<EnemyState>
{
	protected Playable Character { get; } = character;
}

public partial class EnemyAI : Node2D
{
	[Export]
	public double RepathInterval { get; private set; } = 1;

	public override void _Ready()
	{
	}

	public class EnemyStateMachine(LookForTarget lookForTarget, TrackTarget trackTarget) : StateMachine<EnemyState>(lookForTarget)
	{
		public LookForTarget LookForTarget { get; } = lookForTarget;
		public TrackTarget TrackTarget { get; } = trackTarget;
	}

	public EnemyStateMachine Init(Playable character)
	{
		var lookForTarget = new LookForTarget(character);
		var trackTarget = new TrackTarget(character, RepathInterval);

		lookForTarget.Next = trackTarget;
		trackTarget.Next = lookForTarget;

		return new EnemyStateMachine(lookForTarget, trackTarget);
	}

	public class LookForTarget(Playable character, double scanInterval = 0.5) : EnemyState(character)
	{
		private readonly List<Playable> candidates = [];
		private double timer;

		public override void Enter()
		{
			Character.Target = null;
			Character.NavigationPath.Clear();
			timer = 0;
		}

		public override void Exit()
		{
			Character.NavigationPath.Clear();
		}

		public override void Update(double delta)
		{
			PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
			timer += delta;

			// randomly walk around
			if (Character.NavigationPath.Count == 0)
			{
				Vector2I original = playableLayer.TileAt(Character.GlobalPosition);
				Vector2I tile;
				// prevent infinite loop
				int count = 0;
				int max = 27;

				do
				{
					tile = original + new Vector2I(GD.RandRange(-3, 3), GD.RandRange(-3, 3));
				}
				while ((tile == original || !playableLayer.IsPlayable(tile)) && count++ < max);

				if (count < max)
				{
					Character.NavigationPath = playableLayer.FindPath(original, tile);
				}
			}

			Character.FollowPath(delta);

			if (timer < scanInterval) return;
			timer = 0;

			Character.Target = PickRandomTarget();
		}

		private Playable PickRandomTarget()
		{
			float rangeSq = Character.DetectionRange * Character.DetectionRange;

			// prefer possessed character if in range
			Player player = Global.Instance.Player;
			if (player.IsPossessing() && IsValidCandidate(player.Possessed, rangeSq))
			{
				return player.Possessed;
			}

			candidates.Clear();
			AddInRange(Global.Instance.Main.CustomerManager.Characters, rangeSq);
			AddInRange(Global.Instance.Main.WorkstationManager.Characters, rangeSq);

			return candidates.Count == 0 ? null : candidates[GD.RandRange(0, candidates.Count - 1)];
		}

		private void AddInRange(IEnumerable<Playable> source, float rangeSq)
		{
			foreach (Playable playable in source)
			{
				if (IsValidCandidate(playable, rangeSq) && playable.Scareable)
				{
					candidates.Add(playable);
				}
			}
		}

		private bool IsValidCandidate(Playable playable, float rangeSq) =>
			playable != null &&
			playable != Character &&
			playable.ScaredBy == null &&
			Character.GlobalPosition.DistanceSquaredTo(playable.GlobalPosition) <= rangeSq;
		public override bool IsComplete => Character.Target != null;
	}

	public class TrackTarget(Playable character, double repathInterval) : EnemyState(character)
	{
		private double timer;
		public override void Enter()
		{
			Character.NavigationPath.Clear();
			timer = repathInterval;
		}

		public override void Exit()
		{
			Character.Unscare();
			Character.NavigationPath.Clear();
		}

		public override void Update(double delta)
		{
			Playable target = Character.Target;

			bool inScareRange = Character.GlobalPosition.DistanceSquaredTo(target.GlobalPosition) <= Character.ScareRange * Character.ScareRange;

			if (target.ScaredBy == Character)
			{
				if (inScareRange)
				{
					Character.Velocity = Vector2.Zero;
					return;
				}
				Character.Unscare();
			}
			// in scare range AND can see them
			else if (inScareRange && Character.LOS(target.GlobalPosition) && !target.IsPossessed && !target.Scared)
			{
				Character.Velocity = Vector2.Zero;
				Character.Scare();
				return;
			}

			// if can see, directly go after them
			if (Character.LOS(target.GlobalPosition))
			{
				Character.NavigationPath.Clear();
				Character.FollowPath(delta, target.GlobalPosition);
				return;
			}

			// recalculate:
			// - every repathInterval
			// - if the target moves
			// - out of nav
			timer += delta;
			if (timer >= repathInterval || target.CurrentGridPosition != target.PreviousGridPosition || Character.NavigationPath.Count == 0)
			{
				timer = 0;
				PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
				Vector2I targetTile = target.CurrentGridPosition;
				if (target.IsSeated)
				{
					targetTile = target.CustomerStation.GridCoordinate;
				}
				Character.NavigationPath = playableLayer.FindPath(Character.CurrentGridPosition, targetTile);

				// throw away first one to stop jitter
				if (Character.NavigationPath.Count > 1)
				{
					Character.NavigationPath.Dequeue();
				}
			}

			Character.FollowPath(delta);
		}

		public override bool IsComplete
		{
			get
			{
				Playable target = Character.Target;

				// another enemy is scaring them, look for someone else
				if (target.Scared && target.ScaredBy != Character) return true;

				return Character.GlobalPosition.DistanceSquaredTo(target.GlobalPosition) > Character.DetectionRange * Character.DetectionRange;
			}
		}
	}

	public class ExitRestaurant(Playable character) : CustomerState(character)
	{
		public override void Enter()
		{
			PlayableLayer playableLayer = Global.Instance.Main.PlayableLayer;
			Vector2I ExitTile = playableLayer.TileAt(Global.Instance.Main.WorkstationManager.GetRandomExitGP());
			Character.NavigationPath = playableLayer.FindPath(Character.CurrentGridPosition, ExitTile);
		}

		public override void Update(double delta)
		{
			Character.FollowPath(delta);
		}

		public override void Exit()
		{
			// do something
		}

		public override bool IsComplete => Character.NavigationPath.Count == 0;
	}
}