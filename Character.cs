using Godot;
using System;

public partial class Character : CharacterBody3D
{
	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;

	[Export] float Sensitivity = 0.5f;
	[Export] Node3D CamPivot;

	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMoveEvent) 
		{
			RotateY(Mathf.DegToRad(-mouseMoveEvent.Relative.X*Sensitivity));
			CamPivot.RotateX(Mathf.DegToRad(-mouseMoveEvent.Relative.Y*Sensitivity));
			CamPivot.Rotation = new Vector3(Mathf.Clamp(CamPivot.Rotation.X, Mathf.DegToRad(-90), Mathf.DegToRad(45)), CamPivot.Rotation.Y, CamPivot.Rotation.Z);
		}
    }

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("left", "right", "up", "down");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
