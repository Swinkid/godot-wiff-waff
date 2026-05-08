using Godot;
using System;
using System.Dynamic;

public partial class Paddle : StaticBody2D
{

	[Export]
    public int Speed { get; set; } = 400;

	[Export]
    public int PlayerType { get; set; } = 0;

	[Export]
	public bool isOnMenu {get; set;} = true;

	public Vector2 ScreenSize;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
		SetupAnimatedSprite();
		PositionPaddle();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		var velocity = Vector2.Zero;

		if (PlayerType == 1 || PlayerType == 2)
		{
			HandleMovement(ref velocity, delta);
		}

		HandleComputerMovement();
	}

	private void HandleMovement(ref Vector2 velocity, double delta)
	{
		if (Input.IsActionPressed(ResolveInputName(PlayerType, "down")))
		{
			velocity.Y += 1;
		}

		if (Input.IsActionPressed(ResolveInputName(PlayerType, "up")))
		{
			velocity.Y -= 1;
		}

		var animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		if (velocity.Length() > 0)
		{
			velocity = velocity.Normalized() * Speed;
		}

		Position += velocity * (float)delta;
		Position = new Vector2(
			x: Mathf.Clamp(Position.X, 0, ScreenSize.X),
			y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
		);
	}
	
	private void SetupAnimatedSprite()
	{
		var animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		switch (PlayerType)
		{
			case 2:
				animatedSprite2D.Frame = 1;
				break;
			default:
				animatedSprite2D.Frame = 0;
				break;
		}
	}

	private String ResolveInputName(int playerType, String direction)
	{
		if(playerType == 1)
		{
			return $"paddle_one_{direction.ToLower()}";
		}
		else
		{
			return $"paddle_two_{direction.ToLower()}";
		}
	}

	private void PositionPaddle()
	{
		switch (PlayerType)
		{
			case 2:
				Position = new Vector2(ScreenSize.X - 20, ScreenSize.Y / 2);
				break;
			default:
				Position = new Vector2(20, ScreenSize.Y / 2);
				break;
		}
	}

	private void HandleComputerMovement(){
		if (PlayerType == 0 || isOnMenu == true)
		{
			var ball = GetNode<Ball>("/root/Node/Ball");

			if((ball.Position.X < ScreenSize.X / 2) && ball.Direction.X < 0)
			{
				DoMovement(ball);
			} 

			if((ball.Position.X > ScreenSize.X / 2) && ball.Direction.X > 0)
			{
				DoMovement(ball);
			} 
		}
	}

	private void DoMovement(Ball ball)
	{
		if (ball.Position.Y > Position.Y)	
		{
			Position += new Vector2(0, Speed * (float)GetProcessDeltaTime());
		}
		else if (ball.Position.Y < Position.Y)
		{
			Position -= new Vector2(0, Speed * (float)GetProcessDeltaTime());
		}

		Position = new Vector2(
			x: Mathf.Clamp(Position.X, 0, ScreenSize.X),
			y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
		);
	}
}
