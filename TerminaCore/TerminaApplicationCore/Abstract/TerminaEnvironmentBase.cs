using System;
using TerminaCore.TerminaApplicationCore.Contexts;

namespace TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;

public abstract class TerminaEnvironmentBase : IInitializableEnvironment, IDisposable
{
    private TerminaApplicationContext? _gameContext;
    protected TerminaApplicationContext GameContext => _gameContext ?? throw new Exception("GameContext еще не был инициализирован.");

    public virtual void Initialize(TerminaApplicationContext context)
    {
        _gameContext = context;
    }

    public virtual void Dispose()
    {
    }
}