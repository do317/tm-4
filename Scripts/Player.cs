using Godot;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 240.0f;
    [Export] public PackedScene BulletScene { get; set; } = GD.Load<PackedScene>("res://Scenes/Bullet.tscn");
    [Export] public bool UsePooling { get; set; } = true;
    [Export] public int PoolSize { get; set; } = 50;
    [Export] public float FireCooldown { get; set; }  = 0.18f;
    private double cooldownTimer = 0.0;

    private readonly BulletPool bulletPool = new();

    public override void _Ready()
    {
        CallDeferred(nameof(SetupPool));
    }

    private void SetupPool()
    {
        bulletPool.Initialize(GetParent(), BulletScene, PoolSize);
    }
    private void Shoot()
    {
        if (BulletScene == null) return;

        if (UsePooling)
        {
            Bullet pooledBullet = bulletPool.GetBullet();
            if (pooledBullet == null) return; // Krātuve pilnībā aizņemta

            pooledBullet.Fire(GlobalPosition, Transform.X, true);
        }
        else    
        {
            Bullet newBullet = BulletScene.Instantiate<Bullet>();
            GetParent().AddChild(newBullet);
            newBullet.Fire(GlobalPosition, Transform.X, false);
        }
    }
    public override void _PhysicsProcess(double delta)
    {
        LookAt(GetGlobalMousePosition());
        cooldownTimer -= delta;
        if (Input.IsActionPressed("shoot") && cooldownTimer <= 0.0)
        {
            Shoot();
            cooldownTimer = FireCooldown;
        }
        Vector2 input = new Vector2(
            Input.GetAxis("move_left", "move_right"),
            Input.GetAxis("move_up", "move_down")
        );

        if (input != Vector2.Zero)
            input = input.Normalized();

        Velocity = input * Speed;
        MoveAndSlide();
    }
}