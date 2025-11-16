using Godot;

namespace requiem_test;

public partial class EmotionalArea : Area2D {
    public override void _Ready() {
        base._Ready();
        this.BodyEntered += OnBodyEntered;
        this.BodyExited += OnBodyExit;
    }
    
    private void OnBodyEntered(Node2D body) {
        StateManager.Instance.RequestStateChange(StateManager.VisionState.BlindMode);
    }

    private void OnBodyExit(Node2D body) {
        StateManager.Instance.RequestStateChange(StateManager.VisionState.CalmMode);
    }
}