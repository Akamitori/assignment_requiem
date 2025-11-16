using Godot;

namespace requiem_test;

// we are using autoload to generate the instance
// this is appropriate since this is a global state
public partial class StateManager : Node {
    [Export] private CanvasModulate _canvas;
    
    public static StateManager Instance { get; private set; }
    
    public enum VisionState {
        BlindMode,
        CalmMode,
    }

    private VisionState State;

    public override void _Ready() {
        base._Ready();
        State = VisionState.CalmMode;
        _canvas = GetNode<CanvasModulate>("/root/Main/RootCanvas");
        Instance = this;
    }
    
    public void RequestStateChange(VisionState state) {
        State = state;
    }

    public override void _Process(double delta) {
        switch (State) {
            case VisionState.BlindMode:
                var flash = Mathf.Sin(Time.GetTicksMsec() *  0.01f) > 0 ? 1.0f : 0.0f;
                _canvas.Color = new Color(flash, flash, flash);
                break;
            case VisionState.CalmMode:
                _canvas.Modulate = Colors.White;
                break;
        }
    }
}