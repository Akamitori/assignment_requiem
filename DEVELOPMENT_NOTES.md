# Programming Test - Thought Process

**Godot Version:** 4.2.2.stable.mono  
**Download:** https://godotengine.org/download/archive/4.2.2-stable/


## Overview
Built a simple 2D platformer prototype in Godot 4 with C#. Kept it minimal - no fancy art, just functional systems.

## Architecture Decisions

### Player Movement
- Used `CharacterBody2D` with `MoveAndSlide()` - standard for platformers, handles collision out of the box
- Frame-perfect jumps (no coyote time or buffering) - overkill for a test assignment
- Tuned gravity/speed values by feel until movement didn't suck

### Enemy AI
- Simple FSM with two states: Patrolling and Chasing
- Patrol between two `Marker2D` points using `MoveToward` to avoid overshooting
- Vision cone is just an `Area2D` circle - good enough, didn't need actual cone math
- Chase has a timeout timer so enemies don't follow forever
- Clamped enemy position to patrol bounds to prevent falling off platforms
- Color changes (green/red) to visualize state - easier to debug

### Emotional State System
- Singleton pattern with autoload - makes sense for global state
- `CanvasModulate` for screen-wide effects - cleaner than per-object modulation
- Calm mode = normal, Blind mode = flashing screen (sine wave toggle)
- Trigger zones use `Area2D` with `body_entered/exited` signals to switch states
- Went with simple color flashing instead of shaders - wanted something dirty and fast with clear visual cues

## What I'd Do Differently With More Time
- Add coyote time and jump buffering for better feel
- Actual cone-shaped vision instead of circle
- Custom shaders for emotional states instead of basic color modulation
- Smoother transitions between emotional states
- Enemy pathfinding instead of just X-axis movement
- Add a behavior tree system in place for more flexibility