using System;
using Godot;

public partial class Player : CharacterBody2D
{
	[Signal]
	public delegate void VelocityVectorEventHandler(string velocityX, string velocityY);

	[Signal]
	public delegate void JumpEventHandler(string velocityX);

	public const float Speed = 500.0f;
	public const float JumpVelocity = -400.0f;

	public int PhysicsTick = 0;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}
		else
		{
			velocity.X = 0;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
			EmitSignal(SignalName.Jump, velocity.X.ToString());
		}
		else if (Input.IsActionJustReleased("jump") && velocity.Y < 0)
		{
			velocity.Y *= 0.5f;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 direction = Input.GetVector("move_left", "move_right", "jump", "force_down");
		if ((direction != Vector2.Zero) && IsOnFloor())
		{
			velocity.X = direction.X * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(velocity.X, 0, 10f);
		}

		Velocity = velocity;
		EmitSignal(SignalName.VelocityVector,
			(MathF.Truncate(velocity.X * 10f) / 10f).ToString("0.#"),
			(MathF.Truncate(velocity.Y * 10f) / 10f).ToString("0.#")
		);

		MoveAndSlide();
		PhysicsTick++;
	}
}
