using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class Hud : CanvasLayer
{
	public Vector2 ScreenSize;

	private Label _playerOneScore;
	private Label _playerTwoScore;

	private Button _againstPlayerButton;

	private Button _againstAiButton;

	private Label _logo;

	private Ball _ball;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ScreenSize = GetViewport().GetVisibleRect().Size;
		SetupScoreLabel();

		_ball = GetNode<Ball>("/root/Node/Ball");
		_ball.Connect("ScoreChanged", new Callable(this, nameof(OnScoreChanged)));

		_againstAiButton = GetNode<Button>("VsAI");
		_againstPlayerButton = GetNode<Button>("VsPlayer");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void SetupScoreLabel()
	{
		_playerOneScore = GetNode<Label>("PlayerOneScore");
		_playerTwoScore = GetNode<Label>("PlayerTwoScore");
		_logo = GetNode<Label>("Logo");

		_playerOneScore.Text = "0";
		_playerTwoScore.Text = "0";

		_playerOneScore.Position = new Vector2(40, 20);
		_playerTwoScore.Position = new Vector2(ScreenSize.X - 80, 20);
	}

	private void OnScoreChanged(int player)
	{
		if (player == 1)
		{
			var score = int.Parse(_playerOneScore.Text) + 1;

			_playerOneScore.Text = score.ToString();

			if(score > 10)
			{
				OnEndGame("Player One");
			}
		}
		else
		{
			var score = int.Parse(_playerOneScore.Text) + 1;
			
			_playerTwoScore.Text = score.ToString();

			if(score > 10)
			{
				OnEndGame("Player Two");
			}
		}
	}

	private void OnAgainstPlayerButtonPressed()
	{
		HideButtons();
		SetupScoreLabel();

		var _playerOnePaddle = GetNode<Paddle>("/root/Node/PlayerOne");
		var _playerTwoPaddle = GetNode<Paddle>("/root/Node/PlayerTwo");

		_playerOnePaddle.isOnMenu = false;
		_playerTwoPaddle.isOnMenu = false;

		_playerOnePaddle.PlayerType = 1;

		_ball.ResetBall();
	}

	private void OnAgainstAIButtonPressed()
	{
		HideButtons();
		SetupScoreLabel();


		var _playerOnePaddle = GetNode<Paddle>("/root/Node/PlayerOne");
		var _playerTwoPaddle = GetNode<Paddle>("/root/Node/PlayerTwo");

		_playerOnePaddle.isOnMenu = false;
		_playerTwoPaddle.isOnMenu = false;

		_playerOnePaddle.PlayerType = 0;

		_ball.ResetBall();
	}

	private void HideButtons()
	{
		_againstAiButton.Hide();
		_againstPlayerButton.Hide();
		_logo.Hide();
	}

	private void UnhideButtons()
	{
		_againstAiButton.Show();
		_againstPlayerButton.Show();
		_logo.Show();
	}

	private void OnEndGame(String player)
	{
		_logo.Text = $"{player} wins!";
		UnhideButtons();

		var _playerOnePaddle = GetNode<Paddle>("/root/Node/PlayerOne");
		var _playerTwoPaddle = GetNode<Paddle>("/root/Node/PlayerTwo");

		_playerOnePaddle.PlayerType = 0;
		_playerOnePaddle.isOnMenu = true;
		_playerTwoPaddle.isOnMenu = true;
	}
}
