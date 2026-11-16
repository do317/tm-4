using Godot;
using System;
public enum EnemyState { Idle, Patrol, Chase, Attack, Dead }
public partial class Enemy : CharacterBody2D
{
	[Export] public int Hp = 30;
	[Export] public float Speed = 140.0f; 
	protected NavigationAgent2D navAgent;
	[Export] public bool UsePathfinding = true;
	 protected Node2D player;
    protected EnemyState state = EnemyState.Patrol;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GD.Print("Sākuma stāvoklis: ", state);
		player = GetParent()?.GetNodeOrNull<Node2D>("Player");
		navAgent = GetNodeOrNull<NavigationAgent2D>("NavigationAgent2D");
	}

	public bool IsAlive => state != EnemyState.Dead;
	public void TakeDamage(int amount)
	{
		if (!IsAlive || amount <= 0) return;
		Hp -= amount;
		if (Hp <= 0)
		{
			Hp = 0;
			ChangeState(EnemyState.Dead);
			Velocity = Vector2.Zero;
			Modulate = new Color(0.5f, 0.5f, 0.5f, 0.6f);
		}
	}

	protected void ChangeState(EnemyState newState)
	{if (state == EnemyState.Dead || state == newState) return;
		GD.Print("Stāvokļa maiņa: ", state, " -> ", newState);
		state = newState;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsKeyPressed(Key.K)) TakeDamage(3);
		float dist = GlobalPosition.DistanceTo(player.GlobalPosition);
		switch (state)
		{
			case EnemyState.Idle:
			case EnemyState.Patrol:
				Velocity = Vector2.Zero;
				if (dist < 300.0f) ChangeState(EnemyState.Chase);
				break;

			case EnemyState.Chase:
				ChasePlayer();
				break;

			case EnemyState.Attack:
				Velocity = Vector2.Zero;
				if (dist >= 80.0f) ChangeState(EnemyState.Chase);
				break;
		}
	}

	protected void ChasePlayer()
	{
		
		Vector2 dir;
		if (UsePathfinding && navAgent != null)
		{
			navAgent.TargetPosition = player.GlobalPosition;
			Vector2 nextPos = navAgent.GetNextPathPosition();
			dir = (nextPos - GlobalPosition).Normalized();
		}
		else
		{
			dir = (player.GlobalPosition - GlobalPosition).Normalized();
		}

		Velocity = dir * Speed;
		MoveAndSlide();
	}
}
