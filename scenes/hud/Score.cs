using Godot;
using System;

public partial class Score : Label
{
	[Export]
	public int Player { get; set; } = 0;

	private int _score = 0;

	private Label _scoreLabel;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		this.Text = $"Player {Player}: {_score}";
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
