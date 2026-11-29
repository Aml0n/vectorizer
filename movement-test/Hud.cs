using Godot;
using System;

public partial class Hud : Control
{
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	
	public void UpdateVelocityLabel(string velocityX, string velocityY) {
		GetNode<Label>("VelocityLabel").Text = $"X: {velocityX}\n Y: {velocityY}";
	}

	public void UpdateJumpLabel(string velocityX) {
		GetNode<Label>("JumpLabel").Text = velocityX;
	}
}
