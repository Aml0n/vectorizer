using Godot;
using System;

public partial class Game : Node
{
	private const string BOUNCE_SCENE_PATH = "res://bounce.tscn";

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var player = GetNode<Player>("Player");
		player.Jump += OnPlayerJump;
		player.VelocityVector += OnPlayerVelocityVector;
		player.PlaceBounce += OnPlayerPlaceBounce;

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OnPlayerVelocityVector(string velocityX, string velocityY)
	{
		GetNode<Hud>("HUD").UpdateVelocityLabel(velocityX, velocityY);
	}

	private void OnPlayerJump(string velocityX)
	{
		GetNode<Hud>("HUD").UpdateJumpLabel(velocityX);
	}

	private void OnPlayerPlaceBounce(Vector2 playerPosition)
	{
		var position = new Vector2(playerPosition.X, playerPosition.Y);
		var bounceScene = GD.Load<PackedScene>(BOUNCE_SCENE_PATH);
		var bounceInstance = bounceScene.Instantiate<Node2D>();
		bounceInstance.Position = position;
		AddChild(bounceInstance);
	}
}
