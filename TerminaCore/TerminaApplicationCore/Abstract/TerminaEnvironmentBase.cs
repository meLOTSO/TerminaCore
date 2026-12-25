using System;
using TerminaCore.TerminaApplicationCore.Contexts;

namespace TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;

public abstract class TerminaEnvironmentBase : IInitializableEnvironment, IDisposable
{
    private TerminaApplicationContext? _terminaApplicationContext;
    protected TerminaApplicationContext TerminaApplicationContext => _terminaApplicationContext ?? throw new Exception("GameContext еще не был инициализирован.");

    public virtual void Initialize(TerminaApplicationContext context)
    {
        _terminaApplicationContext = context;
    }

    public virtual void Dispose()
    {
    }
}