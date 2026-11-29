using Godot;
using System;

public partial class Level : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var player = GetNode<Player>("Player");
		player.Jump += OnPlayerJump;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	private void OnPlayerVelocityVector(string velocityX, string velocityY) {
		GetNode<Hud>("HUD").UpdateVelocityLabel(velocityX, velocityY);
	}
	
	private void OnPlayerJump(string velocityX) {
		GetNode<Hud>("HUD").UpdateJumpLabel(velocityX);
	}
}
