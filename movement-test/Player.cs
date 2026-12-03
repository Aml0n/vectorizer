using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Godot;

public partial class Player : CharacterBody2D
{
	[Signal]
	public delegate void VelocityVectorEventHandler(string velocityX, string velocityY);

	[Signal]
	public delegate void JumpEventHandler(string velocityX);

	[Signal]
	public delegate void ForceDownPressedEventHandler();

	[Signal]
	public delegate void PlaceBounceEventHandler(Vector2 position);

	public const float Speed = 500.0f;
	public const float JumpVelocity = -700.0f;

	private enum ForceDownState
	{
		Inactive,
		Held,
		Dropping
	}

	private ForceDownState _forceDownState;

	private void OnForceDownTimerTimeout()
	{
		_forceDownState = ForceDownState.Dropping;
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Gets the axis value for horizontal movement. -1, 0, or 1.
		float axis = Input.GetAxis("move_left", "move_right");

		// Handle force down.
		if (Input.IsActionJustPressed("force_down") && !IsOnFloor())
		{
			_forceDownState = ForceDownState.Held;
			EmitSignal(SignalName.ForceDownPressed);
		}

		if (_forceDownState == ForceDownState.Held)
		{
			return;
		}
		else if (_forceDownState == ForceDownState.Dropping)
		{
			_forceDownState = ForceDownState.Inactive;
			velocity = new Vector2(0, 1000);
		}

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
			if (axis != 0)
			{
				velocity.X = Mathf.MoveToward(velocity.X, axis * Speed, Speed * (float)delta);
			}
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
			EmitSignal(SignalName.Jump, velocity.X.ToString());
		}
		// if velocity is negative, the player is moving upwards
		else if (Input.IsActionJustReleased("jump") && velocity.Y < 0)
		{
			velocity.Y *= 0.5f;
		}

		// Handles horizonal movement + ground friction.
		if (axis != 0 && IsOnFloor() && !Input.IsActionPressed("force_down"))
		{
			velocity.X = Mathf.MoveToward(velocity.X, axis * Speed, 10 * Speed * (float)delta);
		}
		else if (IsOnFloor())
		{
			float dragAcceleration = Speed * (float)delta;
			if (Input.IsActionPressed("force_down"))
			{
				dragAcceleration *= 5;
			}

			velocity.X = Mathf.MoveToward(velocity.X, 0, dragAcceleration);
		}


		// Handle twirl.
		if (!IsOnFloor() && Input.IsActionJustPressed("twirl"))
		{
			velocity.Y = -50;
			velocity.X *= 0.80f;
		}

		Velocity = velocity;
		EmitSignal(SignalName.VelocityVector,
			(MathF.Truncate(velocity.X * 10f) / 10f).ToString("0.#"),
			(MathF.Truncate(velocity.Y * 10f) / 10f).ToString("0.#")
		);

		MoveAndSlide();
	}

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("place_bounce"))
		{
			Vector2 playerPosition = GlobalPosition;
			EmitSignal(SignalName.PlaceBounce, Position);
		}
    }

}
