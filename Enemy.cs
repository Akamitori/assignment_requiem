using System;
using Godot;

namespace requiem_test;

public partial class Enemy : Node2D {
    [Export] private Marker2D pointA;
    [Export] private Marker2D pointB;

    [Export] private float ChaseSpeed = 10;
    [Export] private float PatrolSpeed = 6;

    [Export] private Area2D EnemyBody;
    [Export] private Area2D EnemyVision;

    [Export] private float ChaseTime = 3;

    enum EnemyFSMState {
        Patrolling = 0,
        Chasing = 1 ,
    }


    private EnemyFSMState _enemyState;

    private Player _player;
    private float ChaseTimer;
    
    private readonly Vector2[] patrolTargets = new Vector2[2];
    private int currentPatrolTarget = 0;


    private float minX;
    private float maxX;


    private static Color _patrolColor = Colors.Green;
    private static Color _chaseColor = Colors.Red;

    private readonly Color[] _stateColors = new[] {
        _patrolColor,
        _chaseColor
    };
    
    public override void _Ready() {
        base._Ready();
        SetState(EnemyFSMState.Patrolling);
        patrolTargets[0] = pointA.GlobalPosition;
        patrolTargets[1] = pointB.GlobalPosition;

        minX = Mathf.Min(patrolTargets[0].X, patrolTargets[1].X);
        maxX = Mathf.Max(patrolTargets[0].X, patrolTargets[1].X);
        
        currentPatrolTarget = 0;
        EnemyBody.BodyEntered += OnPlayerTouched;
        EnemyVision.BodyEntered += OnPlayerDetected;
    }

    public override void _Process(double delta) {
        base._Process(delta);

        switch (_enemyState) {
            case EnemyFSMState.Patrolling:
                var currentTarget = patrolTargets[currentPatrolTarget];
                var newPosX = Mathf.MoveToward(Position.X, currentTarget.X, PatrolSpeed * (float)delta);

                Position = Position with {
                    X = newPosX
                };

                if (Mathf.IsEqualApprox(Position.X, currentTarget.X)) {
                    PickNextPatrolPoint();
                }
                break;
            case EnemyFSMState.Chasing:
                // this is an overkill since only patrols can kill the player added for completion's sake
                if (_player == null || !IsInstanceValid(_player)) {
                    _enemyState = EnemyFSMState.Patrolling;
                    _player = null;
                    break;
                }
                var playerPos = _player.GlobalPosition;
                var chasePos = Mathf.MoveToward(Position.X, playerPos.X, ChaseSpeed * (float)delta);
                
                // clamp it to prevent fall offs
                Position = Position with {
                    X = Mathf.Clamp(chasePos, minX, maxX)
                };
                
                ChaseTimer -= (float)delta;
                if (ChaseTimer <= 0) {
                    SetState(EnemyFSMState.Patrolling);
                }
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private void SetState(EnemyFSMState state) {
        _enemyState = state;
        
        // we could go with a hashtable for better readability.
        // however we know exactly what to map so this should not be needed
        this.SelfModulate = _stateColors[(int)_enemyState];
    }

    private void PickNextPatrolPoint() {
        ++currentPatrolTarget;
        currentPatrolTarget %= patrolTargets.Length;
    }

    private void OnPlayerDetected(Node2D body) {
        SetState(EnemyFSMState.Chasing);
        
        _player = (Player)body;
        
        // refresh the timer if the player is still in range
        ChaseTimer = 3;
    }

    private void OnPlayerTouched(Node2D body) {
        this._player = null;
        body.QueueFree();
    }
}