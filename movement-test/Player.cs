using System;
using Godot;

public partial class Player : CharacterBody2D
{
	[Signal]
	public delegate void VelocityVectorEventHandler(string velocityX, string velocityY);

	[Signal]
	public delegate void JumpEventHandler(string velocityX);

	public const float Speed = 500.0f;
	public const float JumpVelocity = -600.0f;

/// <summary>
/// Returns the direction of the vector without its magnitude.
/// </summary>
/// <param name="vector"></param>
/// <returns>Returns +1.0 if the vector is positive, -1.0 if negative, and 0 if zero.</returns>
	public static float GetVectorDirection(float vector)
	{
		return vector / MathF.Abs(vector);
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 direction = Input.GetVector("move_left", "move_right", "jump", "force_down");


		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
			velocity.X = GetVectorDirection(direction.X) * Speed;
			EmitSignal(SignalName.Jump, velocity.X.ToString());
		}
		else if (Input.IsActionJustReleased("jump") && velocity.Y < 0)
		{
			velocity.Y *= 0.5f;
		}

		if ((direction != Vector2.Zero) && IsOnFloor() && !Input.IsActionPressed("jump"))
		{
			velocity.X = GetVectorDirection(direction.X) * Speed;
		}
		else if (IsOnFloor())
		{
			velocity.X = Mathf.MoveToward(velocity.X, 0, 0.1f);
		}

		Velocity = velocity;
		EmitSignal(SignalName.VelocityVector,
			(MathF.Truncate(velocity.X * 10f) / 10f).ToString("0.#"),
			(MathF.Truncate(velocity.Y * 10f) / 10f).ToString("0.#")
		);

		MoveAndSlide();
	}
}
