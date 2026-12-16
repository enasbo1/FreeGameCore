using System.Numerics;
namespace JeuFrancCore;

using GameState = (Vector2, Vector2, Vector2);
using GameAction = (bool, bool);

public class Game : Game<ModelLearning, ExposedCore, GameLogik, InitParams, GameState, GameAction>
{
    private int _playerNb;
    private InitParams _initParams;

    public void Init(int playerNb, InitParams initParams)
    {
        _playerNb = playerNb;
        _initParams = initParams;
        _core.SetInitParams(initParams);
        _core.Init();
    }

    public GameAction GetDirection()
    {
        return _core.GetDirection();
    }
    public override GameState Step(float timeStep, GameAction action = default)
    {
        if (_playerNb == 0)
        {
            return IAStep();
        }

        if (_playerNb == 2)
        {
            _core.SetAction(action);
            if (_core.Step(timeStep))
                _core.Init();
            
            return _core.GetState();
        }

        return _core.GetState();
    }
}

public abstract class Game<TModel, TCore, TGLogik, TInitParams, TState, TAction> 
    where TModel : IModelLearning
    where TCore : ACore<TGLogik, TInitParams, TState, TAction>, new()
    where TGLogik : IGameLogik<TState, TAction>, new()
    where TInitParams : new()

{
    protected readonly TCore _core = new();
    protected readonly TGLogik _logik = new();

    public void Init()
    {
        _core.SetInitParams(new TInitParams());
        _core.Init();
    }

    public abstract TState Step(float timeStep, TAction action = default);

    protected TState IAStep()
    {
        _core.GetState();
        //_core.Step();
        return _core.GetState();
    }

    public TState GetState()
    {
        return _core.GetState();
    }

    public float GetReward()
    {
        return _core.GetReward();
    }
}