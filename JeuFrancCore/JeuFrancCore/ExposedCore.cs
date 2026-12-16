using System.Data;
using System.Numerics;
namespace JeuFrancCore;
using GameState = (Vector2, Vector2, Vector2);
using GameAction = (bool, bool);

public struct InitParams
{
    public InitParams()
    {
    }
    public Vector2 FieldSize { get; set; } = Vector2.One;

    public float PlayerRatio { get; set; } = 0.1f;
    public float BallSpeed { get; set; } = 2f;
    public float PlayerSpeed { get; set; } = 1f;
}

public class ExposedCore : ACore<GameLogik, InitParams, GameState, GameAction>
{
    private Vector2 _fieldSize;
    private float _ballSpeed;
    private float _playerSpeed;
    private float _playerRatio;

    public override void SetInitParams(InitParams initParams)
    {
        _fieldSize = initParams.FieldSize;
        _ballSpeed = initParams.BallSpeed;
        _playerSpeed = initParams.PlayerSpeed;
        _playerRatio = initParams.PlayerRatio;
    }

    internal GameAction GetDirection()
    {
        return _logik._up_down;
    }
    public override void Init()
    {
        _state = _logik.Init(_playerSpeed, _ballSpeed, _fieldSize, _playerRatio);
    }
}