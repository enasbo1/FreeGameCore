using Godot;
using JeuFrancCore;
using SNVector2 = System.Numerics.Vector2;

namespace GodoFranc;

public partial class Pong : Node2D
{
	[Export] public ColorRect Ball;
	[Export] public ColorRect Bar1;
	[Export] public ColorRect Bar2;
	[Export] public Label ScoreLabel;

	private const float SCALE = 150f; // pixels par unité du Core
	private static readonly InitParams P = new()
	{
		FieldSize = new SNVector2(20f, 10f),
		PlayerRatio = 0.2f,
		BallSpeed = 10f,
		PlayerSpeed = 8f,
	};

	private readonly Game _game = new();
	private int _score1, _score2;

	public override void _Ready()
	{
		_game.Init(2, P);
		Ball.Size = new Vector2(P.FieldSize.X*5f, P.FieldSize.X*5f);
		var barSize = new Vector2(P.FieldSize.X*5f, 2f * P.PlayerRatio * P.FieldSize.Y * SCALE);
		Bar1.Size = barSize;
		Bar2.Size = barSize;
	}

	public override void _PhysicsProcess(double delta)
	{
		var action = (Input.IsActionJustPressed("p1_toggle"),
			Input.IsActionJustPressed("p2_toggle"));

		var (ball, p1, p2) = _game.Step((float)delta, action);

		float reward = _game.GetReward(); // à ajouter dans Game (voir ci-dessus)
		if (reward != 0f)
		{
			if (reward > 0f) _score2++; else _score1++;
			ScoreLabel.Text = $"{_score1} - {_score2}";
		}

		Place(Ball, ball);
		Place(Bar1, p1);
		Place(Bar2, p2);
	}

	// Core : Y vers le haut. Godot 2D : Y vers le bas, et la position d'un ColorRect est son coin haut-gauche.
	private static void Place(ColorRect node, SNVector2 v)
		=> node.Position = new Vector2(v.X * SCALE, -v.Y * SCALE) - node.Size / 2f;
}
