using Godot;
using System;

public partial class Player : CharacterBody2D
{
	const int HorizontalMoveSpeed = 750;
	const int Gravity = 60;
	const int JumpSpeed = 1500;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		Vector2 currentVelocity = GetPlayerHorizontalInput();
		currentVelocity.Y = GetPlayerVerticalVelocity(Velocity.Y);

        this.Velocity = currentVelocity;
        MoveAndSlide();
	}

	public Vector2 GetPlayerHorizontalInput()
	{
		Vector2 inputDir = Input.GetVector("left", "right", "up", "down");
		inputDir.Y = 0;
		inputDir = inputDir * HorizontalMoveSpeed;
		return inputDir;
	}

	public float GetPlayerVerticalVelocity(float currentVelocity)
	{
		currentVelocity = HandleJump(currentVelocity);

		//Gravity
		currentVelocity += Gravity;
		
		return currentVelocity;
	}

	public float HandleJump(float currentVelocity)
	{
		float verticalVel = currentVelocity;
		
		if(IsOnFloor())
		{
			if(Input.IsActionJustPressed("up"))
			{
				verticalVel = -JumpSpeed;
			}
		}

		return verticalVel;
	}
}
