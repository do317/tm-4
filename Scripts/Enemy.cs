using Godot;
using System;
public enum EnemyState { Idle, Patrol, Chase, Attack, Dead }
public partial class Enemy : CharacterBody2D
{
	[Export] public int Hp = 30;
	[Export] public float Speed = 140.0f; 
	protected NavigationAgent2D navAgent;
	[Export] public bool UsePathfinding = true;
	[Export] public float DetectRange { get; set; } = 360.0f;
	[Export] public float AttackRange { get; set; } = 48.0f;
	[Export] public int AttackDamage { get; set; } = 10;
	[Export] public float AttackInterval { get; set; } = 0.9f;
	[Export] public int ScoreValue { get; set; } = 100;
	[Export] public Color BodyColor { get; set; } = new Color(0.9f, 0.25f, 0.25f);
	 protected Player player;
    protected EnemyState CurrentState = EnemyState.Patrol;
	protected string EnemyName;
	protected double attackCooldown = 0;
    private Vector2 patrolOrigin;
    private int patrolDirection = 1;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        patrolOrigin = GlobalPosition;
		// GD.Print("Sākuma stāvoklis: ", CurrentState);
		player = GetParent()?.GetNodeOrNull<Player>("Player");
		navAgent = GetNodeOrNull<NavigationAgent2D>("NavigationAgent2D");
	}

	public bool IsAlive => CurrentState != EnemyState.Dead;
    public void Setup(Player targetPlayer, Vector2 spawnPos)
    {
        player = targetPlayer;
        GlobalPosition = spawnPos;
        patrolOrigin = spawnPos;
    }
	
    public void EnsureComponents(WaveManager owner)
    {
        if (GetNodeOrNull<CollisionShape2D>("CollisionShape2D") == null)
        {
            CollisionShape2D col = new() { Name = "CollisionShape2D" };
            col.Shape = new CircleShape2D { Radius = 16.0f };
            AddChild(col);
        }

        // Polygon2D visual = GetNodeOrNull<Polygon2D>("Visual");
        // if (visual == null)
        // {
        //     visual = new Polygon2D
        //     {
        //         Name = "Visual",
        //         Polygon = new Vector2[]
        //         {
        //             new(-16, -16), new(16, -12), new(20, 0), new(16, 12), new(-16, 16)
        //         }
        //     };
        //     AddChild(visual);
        // }
        // visual.Color = BodyColor;
		

        Sprite2D visual2 = GetNodeOrNull<Sprite2D>("Visual2");
        if (visual2 == null)
        {
            visual2 = new Sprite2D
            {
                Name = "Visual2",
				Texture = this is Shooter ? owner.textureEnemyShooter : owner.textureEnemy,
            };
			visual2.Transform = visual2.Transform.Scaled(new Vector2(0.2f,0.2f));
            AddChild(visual2);
        }

        if (GetNodeOrNull<NavigationAgent2D>("NavigationAgent2D") == null)
        {
            NavigationAgent2D agent = new()
            {
                Name = "NavigationAgent2D",
                PathDesiredDistance = 16.0f,
                TargetDesiredDistance = 20.0f
            };
            AddChild(agent);
        }
    }
    public override void _PhysicsProcess(double delta)
    {
        if (CurrentState == EnemyState.Dead) return;

        if (player != null && player.IsAlive)
        {
            float dist = GlobalPosition.DistanceTo(player.GlobalPosition);
            if (dist < AttackRange)
            {
                ChangeState(EnemyState.Attack);
            }
            else if (dist < DetectRange)
            {
                ChangeState(EnemyState.Chase);
            }
            else
            {
                ChangeState(EnemyState.Patrol);
            }
        }
        else
        {
            ChangeState(EnemyState.Patrol);
        }

        switch (CurrentState)
        {
            case EnemyState.Idle:
                Velocity = Vector2.Zero;
                break;

            case EnemyState.Patrol:
                Velocity = new Vector2(patrolDirection * (Speed * 0.5f), 0);
                if (Mathf.Abs(GlobalPosition.X - patrolOrigin.X) > 90.0f)
                {
                    patrolDirection *= -1;
                }
                break;

            case EnemyState.Chase:
                ChasePlayer();
                break;

            case EnemyState.Attack:
                Velocity = Vector2.Zero;
                PerformAttack(delta);
                break;
        }

        MoveAndSlide();
    }

    protected virtual void ChasePlayer()
    {
        if (player == null) return;

        if (UsePathfinding && navAgent != null)
        {
            navAgent.TargetPosition = player.GlobalPosition;
            Vector2 nextPoint = navAgent.GetNextPathPosition();
            Vector2 dir = (nextPoint - GlobalPosition).Normalized();
            Velocity = dir * Speed;
            LookAt(nextPoint);
        }
        else
        {
            Vector2 dir = (player.GlobalPosition - GlobalPosition).Normalized();
            Velocity = dir * Speed;
            LookAt(player.GlobalPosition);
        }
    }

    protected virtual void PerformAttack(double delta)
    {
        if (player == null || !player.IsAlive) return;

        LookAt(player.GlobalPosition);
        attackCooldown -= delta;

        if (attackCooldown <= 0.0)
        {
            attackCooldown = AttackInterval;
			GD.Print(this);
            player.TakeDamage(AttackDamage);
        }
    }

    public void TakeDamage(int amount)
    {
        if (CurrentState == EnemyState.Dead || amount <= 0) return;

        Hp -= amount;
        if (Hp <= 0)
        {
            Hp = 0;
            Velocity = Vector2.Zero;
            ChangeState(EnemyState.Dead);
        }
    }
	
    public void ChangeState(EnemyState newState)
    {
        if (CurrentState == EnemyState.Dead || CurrentState == newState) return;
        CurrentState = newState;
    }
}
