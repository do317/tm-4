using Godot;

public partial class Bullet : Area2D
{
    [Export] public float Speed { get; set; } = 700.0f;
    [Export] public int Damage { get; set; } = 10;
    [Export] public float MaxLifetime { get; set; } = 2.0f;

    private Vector2 direction = Vector2.Right;
    private float lifetime = 0.0f;

    public bool IsActive { get; private set; } = false;
	public Node2D source;
    public bool UsePool { get; set; } = false;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!IsActive) return;

        GlobalPosition += direction * Speed * (float)delta;
        lifetime -= (float)delta;

        if (lifetime <= 0.0f)
        {
            if (UsePool) Deactivate();
            else QueueFree();
        }
    }

    public void Fire(Vector2 startPos, Vector2 moveDir, bool fromPool, Node2D source)
    {
        GlobalPosition = startPos;
        direction = moveDir.Normalized();
        Rotation = direction.Angle();
        lifetime = MaxLifetime;
		this.source= source;
        UsePool = fromPool;
        SetActiveState(true);
    }

    public void Deactivate()
    {
        SetActiveState(false);
    }

    public void SetActiveState(bool active)
    {
        IsActive = active;
        Visible = active;
        SetPhysicsProcess(active);
        SetDeferred(Area2D.PropertyName.Monitoring, active);
    }

    private void OnBodyEntered(Node2D body)
    {
        if (!IsActive || body == source) return;

		if(body is Player plr)
			plr.TakeDamage(Damage);
        else if (body is Enemy enemy)
            enemy.TakeDamage(Damage);

        if (UsePool) Deactivate();
        else QueueFree();
    }
}