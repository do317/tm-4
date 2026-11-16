using Godot;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 240.0f;

    public override void _PhysicsProcess(double delta)
    {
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