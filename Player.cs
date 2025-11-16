using Godot;

namespace requiem_test;

public partial class Player : CharacterBody2D {
    [Export] private float gravity = 750;
    [Export] private float run_speed = 150;
    [Export] private float jump_speed = -300;


    enum PlayerState {
        IDLE,
        RUN,
        JUMP,
    };

    private PlayerState CurrentState;


    public override void _Ready() {
        base._Ready();
        CurrentState = PlayerState.IDLE;
    }


    // simple physics based movement
    public override void _PhysicsProcess(double delta) {
        var oldY = Velocity.Y;
        Velocity = Velocity with { Y = (float)(oldY + gravity * delta) };
        HandleInput();
        MoveAndSlide();
    }

    private void HandleInput() {
        var right = Input.IsActionPressed("right");
        var left = Input.IsActionPressed("left");
        var jump = Input.IsActionPressed("jump");

        Velocity = Velocity with { X = 0 };

        var xModifier = 0;
        if (right) {
            xModifier += 1;
        }

        if (left) {
            xModifier -= 1;
        }

        var newX = Velocity.X + run_speed * xModifier;
        Velocity = Velocity with { X = newX };

        if (jump && IsOnFloor()) {
            CurrentState = PlayerState.JUMP;
            Velocity = Velocity with { Y = jump_speed };
        }

        if (CurrentState == PlayerState.IDLE && Velocity.X != 0) {
            CurrentState = PlayerState.RUN;
        }

        if (CurrentState == PlayerState.RUN && Mathf.IsEqualApprox(Velocity.X, 0)) {
            CurrentState = PlayerState.IDLE;
        }

        if ((CurrentState == PlayerState.IDLE || CurrentState == PlayerState.RUN) && !IsOnFloor()) {
            CurrentState = PlayerState.JUMP;
        }
    }
}