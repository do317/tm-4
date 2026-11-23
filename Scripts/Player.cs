using Godot;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 240.0f;
    [Export] public PackedScene BulletScene { get; set; } = GD.Load<PackedScene>("res://Scenes/Bullet.tscn");
    [Export] public bool UsePooling { get; set; } = false;
    private void Shoot()
    {
        if (BulletScene == null) return;

        Bullet bullet = BulletScene.Instantiate<Bullet>();
        GetParent().AddChild(bullet);
        bullet.Fire(GlobalPosition, Transform.X, false);
    }
    public override void _PhysicsProcess(double delta)
    {
        LookAt(GetGlobalMousePosition());

    if (Input.IsActionJustPressed("shoot"))
    {
        Shoot();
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