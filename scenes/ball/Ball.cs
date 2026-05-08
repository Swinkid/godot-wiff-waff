using Godot;
using System;

public partial class Ball : CharacterBody2D
{

	[Export]
    public int Speed { get; set; } = 400;

	public Vector2 ScreenSize;

	public Vector2 Direction { get; set; } = new Vector2(0, 0);

	[Signal]
	public delegate void ScoreChangedEventHandler(int player);

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
		Position = new Vector2(ScreenSize.X / 2, ScreenSize.Y / 2);
		Direction = GetRandomDirection();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		var collision = MoveAndCollide(Direction * Speed * (float)delta);

		if(collision != null)
		{
			Direction = Direction.Bounce(collision.GetNormal());
		}

		if(Position.X < 0 || Position.X > ScreenSize.X)
		{
			var scoringPlayer = Position.X < 0 ? 2 : 1;
			EmitSignal(SignalName.ScoreChanged, scoringPlayer);

			ResetBall();
		}
	}

	private Vector2 GetRandomDirection()
	{
		var newDirection = new Vector2();
		newDirection.X = GD.Randf() > 0.5f ? 1.0f : -1.0f;
		newDirection.Y = (float)GD.Randfn(-1.0, 1.0);
		return newDirection.Normalized();
	}

	public void IncreaseSpeed()
	{
		GD.Print("Increasing speed: " + Speed);
		Speed += 50;
	}

	public void ResetBall()
	{
		Position = new Vector2(ScreenSize.X / 2, ScreenSize.Y / 2);
		Direction = GetRandomDirection();
		Speed = 400;
	}
}
